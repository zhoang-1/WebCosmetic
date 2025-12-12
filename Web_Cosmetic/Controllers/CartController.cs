using Microsoft.AspNetCore.Mvc;
using Web_Cosmetic.Models;
using Web_Cosmetic.Services.Interfaces;

namespace Web_Cosmetic.Controllers
{
    public class CartController : Controller
    {
        private readonly IProductsServices _productsService;
        private readonly ICartService _cartService;
        public CartController(IProductsServices productsService, ICartService cartService)
        {
            _productsService = productsService;
            _cartService = cartService;
        }
        [HttpGet]
        [Route("/gio-hang")]
        public IActionResult GioHang()
        {
            var cart = _cartService.GetCart(HttpContext);
            return View(cart);
        }


        [HttpPost]
        [Route("/gio-hang/add")]
        public IActionResult AddToCart(int maSanPham, int soLuong = 1)
        {
            var product = _productsService.GetById(maSanPham);
            if (product == null) return NotFound();

            var item = new CartItem
            {
                MaSanPham = product.MaSanPham,
                TenSanPham = product.TenSanPham,
                DuongDanAnh = product.HinhAnh,
                GiaBan = product.GiaBan,
                GiaCu = product.GiaNhap,
                SoLuong = soLuong
            };

            _cartService.AddToCart(HttpContext, item);

            var cart = _cartService.GetCart(HttpContext);
            return Json(new { success = true, count = cart.Sum(x => x.SoLuong) });
        }

        [HttpPost("remove")]
        public IActionResult Remove(int maSanPham)
        {
            _cartService.RemoveFromCart(HttpContext, maSanPham);
            return Json(new { success = true });
        }

        [HttpPost("update")]
        public IActionResult Update(int maSanPham, int soLuong)
        {
            _cartService.UpdateQuantity(HttpContext, maSanPham, soLuong);
            var cart = _cartService.GetCart(HttpContext);
            var item = cart.FirstOrDefault(x => x.MaSanPham == maSanPham);
            return Json(new { success = true, thanhTien = item?.ThanhTien });
        }
    }
}
