using Web_Cosmetic.Models;

namespace Web_Cosmetic.Services.Interfaces
{
    public interface ICartService
    {
        List<CartItem> GetCart(HttpContext httpContext);
        void SaveCart(HttpContext httpContext, List<CartItem> cart);
        void AddToCart(HttpContext httpContext, CartItem item);
        void RemoveFromCart(HttpContext httpContext, int maSanPham);
        void UpdateQuantity(HttpContext httpContext, int maSanPham, int soLuong);
    }
}
