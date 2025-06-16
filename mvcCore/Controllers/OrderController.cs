using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using mvcCore.Hubs;
using mvcCore.Models;

namespace mvcCore.Controllers
{
    public class OrderController : Controller
    {
        private readonly IHubContext<NotificationsHub> _hubcontext;
        private readonly BookShopContext _bookShopContext;
        private readonly CartService _cartService;
        private readonly UserManager<ApplicationUser> _userManager;

        public OrderController(IHubContext<NotificationsHub> hub,BookShopContext bookShopContext, CartService cartService, UserManager<ApplicationUser> userManager)
        {
            _bookShopContext = bookShopContext;
            _cartService = cartService;
            _userManager = userManager;
            _hubcontext = hub;
        }

        public async Task<IActionResult> orders()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized();
            }
            var invoices=await _bookShopContext.Invoices.
                Where(x => x.UserId == user.Id).ToListAsync();

            return View(invoices);
        }

        public async Task<IActionResult> Index(int invoiceId)
        {
            var orders=await _bookShopContext.Orders
                        .Include(o=>o.Book)
                        .Include(o=>o.Invoice)
                        .Where(o => o.InvoiceId == invoiceId)
                        .ToListAsync();
            return View(orders);
        }

        [HttpGet]
        public IActionResult AddressForm()
        {
            return View();
        }



        [HttpPost]
        public async Task<IActionResult> Checkout(Address address)
        {
            if (!ModelState.IsValid)
            {
                return View("Cart","Book" );
            }
            var cartitems =_cartService.GetCartItems();

            if(cartitems == null || !cartitems.Any()) {
                TempData["Message"] = "Your cart is empty!";
                return RedirectToAction("Cart", "Book");
            }
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized();
            }

            var invoice = new Invoice
            {
                InvoiceDate = DateTime.Now,
                TotalAmount = cartitems.Sum(b => b.TotalPrice),
                UserId = user.Id,
                Status = "Pending",
                Address = $"{address.Street},{address.City},{address.State},{address.Country}",


            };

            _bookShopContext.Invoices.Add(invoice);
            await _bookShopContext.SaveChangesAsync();



            foreach (var item in cartitems)
            {
                var order = new Order { 
                    
                    InvoiceId=invoice.Id,
                    BookId=item.BookId,
                    Price=item.Price,
                    Quantity=item.Quantity,
                    TotalPrice=item.TotalPrice,
                    
                    
                };
                _bookShopContext.Orders.Add(order);
            }
            await _bookShopContext.SaveChangesAsync();
            _cartService.ClearCart();

            await _hubcontext.Clients.All.SendAsync("ReceiveNotification", $"New order placed by {user.FullName}!");

            TempData["Message"] = "Order placed successfully!";
            return RedirectToAction("Index", new { invoiceId = invoice.Id });
        }

        public async Task<IActionResult> Remove(int id)
        {
            var order=await _bookShopContext.Orders.FindAsync(id);
            if(order == null)
            {
                return NotFound();
            }
            _bookShopContext.Orders.Remove(order);
            await _bookShopContext.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Cancel()
        {

            _bookShopContext.Orders.RemoveRange(_bookShopContext.Orders);
            await _bookShopContext.SaveChangesAsync();
            return RedirectToAction("Index");
        }


    }
}
