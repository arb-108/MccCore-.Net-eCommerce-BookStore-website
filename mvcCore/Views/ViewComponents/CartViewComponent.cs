using Microsoft.AspNetCore.Mvc;
using mvcCore.Models;

namespace mvcCore.ViewComponents
{
    public class CartViewComponent : ViewComponent
    {
        private readonly CartService _cartService;

        public CartViewComponent(CartService cartService)
        {
            _cartService = cartService;
        }

        public IViewComponentResult Invoke()
        {
            var cartItemCount = _cartService.GetCartItems().Count;
            return View(cartItemCount);
        }
    }
}
