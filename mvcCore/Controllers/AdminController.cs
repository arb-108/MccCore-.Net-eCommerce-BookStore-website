using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using mvcCore.Models;
using System.Threading.Tasks;

namespace mvcCore.Controllers
{
	[Authorize(Roles ="Admin")]
	public class AdminController : Controller
	{
		private readonly RoleManager<IdentityRole> _roleManager;
		private readonly BookShopContext _context;
		private readonly CartService _cartService;
		private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(RoleManager<IdentityRole> roleManager, BookShopContext context, CartService cartService, UserManager<ApplicationUser> userManager)
        {
            _roleManager = roleManager;
            _context = context;
            _cartService = cartService;
            _userManager = userManager;
        }

        public IActionResult Index()
		{
			return View();
		}

		public async Task<IActionResult> Dashboard()
		{
			var cancelledorder = await _context.Invoices.CountAsync(i=>i.Status=="Cancel");
			var deliveredorder = await _context.Invoices.CountAsync(i => i.Status == "Delivered");
			int totalorder = await _context.Invoices.CountAsync();
			int pendingorder = await _context.Invoices.CountAsync(i=>i.Status=="Pending");
            var books = await _context.Books.Where(b => b.Category == "Computing")
               .Take(200) // Limit the results to 200 records
               .ToListAsync();
			var dashboardmodel = new DashboardViewModel
			{
				CancelledOrders = cancelledorder,
				DeliveredOrders = deliveredorder,
				TotalOrders = totalorder,
				PendingOrders = pendingorder,
				Books = books
			};

            return View(dashboardmodel);
		}
        public async Task<IActionResult> Books()
		{
            var books = await _context.Books.Where(b => b.Category == "Computing")
               .Take(200) // Limit the results to 200 records
               .ToListAsync(); // Execute the query asynchronously

            return View(books);
		}
        public async Task<IActionResult> UsersManagerView()
        {
            var users = await _userManager.Users.ToListAsync();

            var userViewModels = new List<ApplicationUserViewModel>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                userViewModels.Add(new ApplicationUserViewModel
                {
                    Id = user.Id,
                    Email = user.Email,
                    FullName = user.FullName,
                    Role = roles.FirstOrDefault()
                });
            }

            return View(userViewModels);
        }

        public async Task<IActionResult> Orders(string status="all")
        {
            List<Invoice> invoices;
            if (status == "all")
			{
				 invoices = await _context.Invoices.ToListAsync();
			}
			else
			{
                invoices = await _context.Invoices.Where(o=>o.Status==status).ToListAsync();
            }

            return View(invoices);
        }


		public async Task<IActionResult> OrderDelivered(int id)
		{
            var invoice =await  _context.Invoices.FirstOrDefaultAsync(inv=>inv.Id==id);
			if (invoice != null)
			{
				invoice.Status = "Delivered";
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Orders","Admin");
		}
        public async Task<IActionResult> OrderCancel(int id)
        {
            var invoice = await _context.Invoices.FirstOrDefaultAsync(inv => inv.Id == id);
            if (invoice != null)
            {
                invoice.Status = "Cancel";
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Orders", "Admin");
        }

        [Authorize(Policy = "HRPolicy")]
        public IActionResult HRDashboard()
        {
            return View();
        }

        public IActionResult Create()
		{
			return View();
		}

		[HttpPost]
		public async Task<IActionResult> Create(string roleName)
		{
			if (!string.IsNullOrWhiteSpace(roleName))
			{
				var roleExists = await _roleManager.RoleExistsAsync(roleName);
				if (!roleExists)
				{
					var result = await _roleManager.CreateAsync(new IdentityRole(roleName));
					if (result.Succeeded)
					{
						return RedirectToAction("Index","home");
					}
					else
					{
						foreach (var error in result.Errors)
						{
							ModelState.AddModelError(string.Empty, error.Description);
						}
					}
				}
				else
				{
					ModelState.AddModelError(string.Empty, "Role already exists.");
				}
			}
			else
			{
				ModelState.AddModelError(string.Empty, "Role name cannot be empty.");
			}

			return View();
		}
	}
}
