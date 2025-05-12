using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace mvcCore.Models
{
    public class CartService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly UserManager<ApplicationUser> _userManager;
        private const string CartSessionKey = "Cart_";

        public CartService(IHttpContextAccessor httpContextAccessor,UserManager<ApplicationUser> userManager)
        {
            _httpContextAccessor = httpContextAccessor;
            _userManager = userManager;

        }

        private string GetCartSessionKey()
        {
            var user=_httpContextAccessor.HttpContext?.User;
            if(user?.Identity?.IsAuthenticated==true)
            {
                var userId=_userManager.GetUserId(user);

                return $"{CartSessionKey}{userId}";
            }
            return $"{CartSessionKey}Guest";

		}

        public List<CartItem> GetCartItems()
        {
            var session = _httpContextAccessor.HttpContext.Session;
            var cartJson = session.GetString(GetCartSessionKey());
            return cartJson != null ? JsonConvert.DeserializeObject<List<CartItem>>(cartJson) : new List<CartItem>();
        }

        public void AddToCart(CartItem item)
        {
            var cart = GetCartItems();
            var existingItem = cart.FirstOrDefault(c => c.BookId == item.BookId);

            if (existingItem != null)
            {
                existingItem.Quantity += item.Quantity;
                existingItem.TotalPrice += item.Price;
            }
            else
            {
                cart.Add(item);
            }

            SaveCart(cart);
        }

        public void RemoveFromCart(int bookId)
        {
            var cart = GetCartItems();
            var item = cart.FirstOrDefault(c => c.BookId == bookId);
            if (item != null)
            {
                cart.Remove(item);
                SaveCart(cart);
            }
        }

        public void ClearCart()
        {
            SaveCart(new List<CartItem>());

        }

        private void SaveCart(List<CartItem> cart)
        {
            var session = _httpContextAccessor.HttpContext.Session;
            session.SetString(GetCartSessionKey(), JsonConvert.SerializeObject(cart));
        }
    }
}
