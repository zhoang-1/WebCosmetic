using Microsoft.AspNetCore.Cors.Infrastructure;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using Web_Cosmetic.Models;
using Web_Cosmetic.Models.EF;
using Web_Cosmetic.Services.Interfaces;


namespace Web_Cosmetic.Services
{
    public class CartService : ICartService
    {
        private const string SessionKey = "Cart";

        public List<CartItem> GetCart(HttpContext httpContext)
            {
                var session = httpContext.Session.GetString(SessionKey);
                if (string.IsNullOrWhiteSpace(session))
                    return new List<CartItem>(); // Nếu session trống, trả về list rỗng

                try
                {
                    var cart = JsonConvert.DeserializeObject<List<CartItem>>(session);
                    return cart ?? new List<CartItem>(); // Nếu deserialize ra null
                }
                catch
                {
                    // Nếu JSON không hợp lệ, reset giỏ hàng
                    return new List<CartItem>();
                }
            }

            public void SaveCart(HttpContext httpContext, List<CartItem> cart)
            {
                httpContext.Session.SetString(SessionKey, JsonConvert.SerializeObject(cart));
            }

            public void AddToCart(HttpContext httpContext, CartItem item)
            {
                var cart = GetCart(httpContext);
                var existing = cart.FirstOrDefault(x => x.MaSanPham == item.MaSanPham);
                if (existing != null)
                {
                    existing.SoLuong += item.SoLuong;
                }
                else
                {
                    cart.Add(item);
                }
                SaveCart(httpContext, cart);
            }

            public void RemoveFromCart(HttpContext httpContext, int maSanPham)
            {
                var cart = GetCart(httpContext);
                cart.RemoveAll(x => x.MaSanPham == maSanPham);
                SaveCart(httpContext, cart);
            }

            public void UpdateQuantity(HttpContext httpContext, int maSanPham, int soLuong)
            {
                var cart = GetCart(httpContext);
                var item = cart.FirstOrDefault(x => x.MaSanPham == maSanPham);
                if (item != null)
                {
                    item.SoLuong = soLuong;
                }
                SaveCart(httpContext, cart);
            }
        }
    }

