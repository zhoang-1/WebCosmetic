using Microsoft.AspNetCore.Mvc;
using Web_Cosmetic.Services.Interfaces;

namespace Web_Cosmetic.Controllers
{
    public class ProductsController : Controller
    {
        public readonly IProductsServices _productsService;
        public readonly ICosmeticServices _cosmeticServices;
        public ProductsController(IProductsServices productsService, ICosmeticServices cosmeticServices)
        {
            _productsService = productsService;
            _cosmeticServices = cosmeticServices;
        }
        [Route("/sanpham")]
        public IActionResult Products()
        {
            var product = _productsService.GetNewProducts(27);
            return View(product);
        }
        [Route("/skin-care")]
        public IActionResult SkinCare()
        {
            var product = _productsService.GetDanhMucSkinCareAll();
            return View(product);
        }
        [Route("/make-up")]
        public IActionResult MakeUp()
        {
            var product = _productsService.GetDanhMucMakeUpAll();
            return View(product);
        }
        [Route("/mask")]
        public IActionResult Mask()
        {
            var product = _productsService.GetDanhMucMaskAll();
            return View(product);
        }
        [HttpGet]
        [Route("/san-pham/chi-tiet-san-pham/{id}")]
        public IActionResult ProductDetail(int id)
        {
            var product = _productsService.GetById(id); // trả về 1 SanPham
            if (product == null)
                return NotFound();

            return View(product);
        }
    }
}
