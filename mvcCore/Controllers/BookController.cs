using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using mvcCore.Models;
using X.PagedList;
using X.PagedList.Extensions;

namespace mvcCore.Controllers
{
    public class BookController : Controller
    {
        private readonly BookShopContext _context;

        private readonly CartService _cartService;

        public BookController(BookShopContext context, CartService cartService)
        {
            _context = context;
            _cartService = cartService;
        }

        public async Task<IActionResult> List()
        {
            var books = await _context.Books.Where(b => b.Category== "Computing")
                .Take(200) // Limit the results to 200 records
                .ToListAsync(); // Execute the query asynchronously

            return View(books);
        }

        [HttpGet]
        //[Authorize]
        public async Task<IActionResult> Productlist(int ? page)
        {
            int pageSize = 12;
            int pageNumber = page ?? 1; 

            var booksQuery = _context.Books
                .Where(b => b.Category == "Computing")
                .OrderBy(b => b.Id) 
                .Take(200);

           
            var books = await booksQuery.ToListAsync();
            var pagedBooks = books.ToPagedList(pageNumber, pageSize);

            return View(pagedBooks);
        }

        [HttpPost]
        public async Task<IActionResult> Productlist(int? page, string bookname)
        {
            int pageSize = 12;
            int pageNumber = page ?? 1;

            var tempbooks = _context.Books
                .Where(b => b.Category == "Computing");

            if (!string.IsNullOrEmpty(bookname))
            {
                tempbooks = tempbooks.Where(b => b.Name.ToLower().Contains(bookname.ToLower()));
            }

            var books = await tempbooks.OrderBy(b => b.Id).Take(200).ToListAsync();
            var pagedBooks = books.ToPagedList(pageNumber, pageSize);

            return View(pagedBooks);
        }


        public ViewResult bookform()
        {
            return View();
        }

        //public viewresult details(int id)
        //{
        //    var book = _context.books.where(book => book.id == id);
        //    return view(book);
        //}

        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
            {
                return BadRequest(); // Ensures valid ID
            }

            var book = await _context.Books.FindAsync(id);

            if (book == null)
            {
                return NotFound();
            }

            return View(book);
        }


        //cart
        public async Task<IActionResult> AddToCart(int id)
        {
            var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == id);
            if (book == null)
                return RedirectToAction("Cart", "Book");

            var cartItem = new CartItem
            {
                BookId = book.Id,
                BookName = book.Name,
                ImagePath = book.ImagePath,
                Price = book.Price ?? 0,
                Quantity = 1,
                TotalPrice=(book.Price ?? 0)*1,

            };

            _cartService.AddToCart(cartItem);
            return RedirectToAction("productlist","Book");
        }

        public IActionResult Cart()
        {
            var cartItems = _cartService.GetCartItems();
            return View(cartItems);
        }

        public IActionResult RemoveFromCart(int id)
        {
            _cartService.RemoveFromCart(id);
            return RedirectToAction("Cart");
        }

        public IActionResult ClearCart()
        {
            _cartService.ClearCart();
            return RedirectToAction("productlist","Book");
        }
    }
}
