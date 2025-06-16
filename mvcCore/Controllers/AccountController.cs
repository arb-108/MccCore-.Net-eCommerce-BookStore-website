using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using mvcCore.Models;
using mvcCore.ViewModels;
using System.Security.Claims;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace mvcCore.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public AccountController(SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]

        public async Task<IActionResult> Login(loginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password,false,false);
                if (result.Succeeded)
                {
                    var user = await _userManager.FindByEmailAsync(model.Email);
                    if (user == null)
                    {
                        ModelState.AddModelError(string.Empty, "Email not found.");
                        return View(model);
                    }
                    if (await _userManager.IsInRoleAsync(user, "Admin")){
                        return RedirectToAction("Dashboard", "Admin");
                    }
                    return RedirectToAction("index", "Home");
                }
                else
                {
                        ModelState.AddModelError(string.Empty,"Incorrect Password hai");


                    return View(model);
                }
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]

        public async Task<IActionResult> Register(registerViewModel model) {

           if(ModelState.IsValid)
            {
                ApplicationUser user = new ApplicationUser
                {
                    FullName = model.FullName,
                    Email = model.Email,
                    UserName = model.Email,
                };

                var result= await _userManager.CreateAsync(user,model.Password);
                if (result.Succeeded)
                {
                    //var claim = new Claim("Department", "HR");
                    await _userManager.AddToRoleAsync(user, "User");
                    //await _userManager.AddClaimAsync(user, claim);
                    return RedirectToAction("Login", "Account");
                }
                else
                {
                    
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);

                    }
                    return View(model);
                }

            }
            return View(model);
        }
        [HttpGet]
        public IActionResult VerifyEmail()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> VerifyEmail(verifyViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user= await _userManager.FindByNameAsync(model.Email);
                if (user == null)
                {
                    ModelState.AddModelError(string.Empty, "Email is not Verified");
                    return  View(model);
                }
                else
                {
                    return RedirectToAction("changePassword", "Account",new {username=user.UserName});
                }
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult changePassword(string username)
        {
            if (username.IsNullOrEmpty())
            {
                return RedirectToAction("VerifyEmail", "Account");
            }
            
            return View(new changePasswordViewModel { Email=username});
        }
        [HttpPost]
        public async Task<IActionResult> changePassword(changePasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByNameAsync(model.Email);
                if (user != null)
                {
                    var result=await _userManager.RemovePasswordAsync(user);
                    if (result.Succeeded)
                    {
                        result=await _userManager.AddPasswordAsync(user,model.NewPassword);
                        if (result.Succeeded)
                        {
                            return RedirectToAction("Login", "Account");
                        }
                        else
                        {
                            foreach (var error in result.Errors)
                            {
                                ModelState.AddModelError(string.Empty, error.Description);

                            }
                            return View(model);

                        }
                    }
                    else
                    {
                        foreach (var error in result.Errors)
                        {
                            ModelState.AddModelError(string.Empty, error.Description);

                        }
                        return View(model);
                    }

                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Email not found");
                }

            }
            else
            {
                ModelState.AddModelError(string.Empty, "Something go wrong!!!!");
            }
            return View();
        }

        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("index", "home");
        }
    }
}
