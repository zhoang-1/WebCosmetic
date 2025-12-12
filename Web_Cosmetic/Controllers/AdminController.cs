using Microsoft.AspNetCore.Mvc;
using Web_Cosmetic.Models.Entities;
using Web_Cosmetic.Models.ViewModels;
using Web_Cosmetic.Services;
using Web_Cosmetic.Services.Interfaces;

namespace Web_Cosmetic.Controllers
{
    public class AdminController : Controller
    {
        public readonly IAdminServices _adminServices;
        public readonly ICosmeticServices _cosmeticServices;
        public readonly IProductsServices _productsServices;
        public AdminController(IAdminServices adminServices, ICosmeticServices cosmeticServices, IProductsServices productsServices)
        {
            _adminServices = adminServices;
            _cosmeticServices = cosmeticServices;
            _productsServices = productsServices;
        }
        [Route ("/admin")]
        public IActionResult HomeAdmin()
        {
            return View();
        }
        [Route("/admin/admin-order")]
        public IActionResult OrderAdmin()
        {
            return View();
        }
        [Route("/admin/admin-customer")]
        public IActionResult CustomerAdmin()
        {
            return View();
        }
        [Route("/admin/admin-report")]
        public IActionResult ReportAdmin()
        {
            return View();
        }
        [Route("/admin/admin-promotion")]
        public IActionResult PromotionAdmin()
        {
            
            return View();
        }
        [Route("/admin/admin-article")]
        
        public IActionResult ArticleAdmin()
        {
           
            return View();
        }
        [Route("/admin/admin-setting")]
        public IActionResult SettingAdmin()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetCustomer()
        {
            try
            {
                var data = await _adminServices.GetCustomerAsync();
                return Json(data);
            }
            catch (Exception ex)
            {
                
                return Json( new List<KhachHangVM>());
            }
        }
        //[HttpDelete]
        //public async Task<IActionResult> Delete(int id)
        //{
        //    try
        //    {
        //        //var result = await _adminServices.DeleteCustomerAsync(id);
        //        return Json(new { success = true, message = "Xóa khách hàng thành công" });
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = false, message = "Lỗi khi xóa khách hàng: " + ex.Message });
        //    }
        //}
        [HttpGet]
        public async Task<IActionResult> GetAllOrderSystem()
        {
            var list = await _adminServices.GetAllOrderAsync();
            return Json(list);
        }
        [HttpGet]
        public async Task<IActionResult> GetOrderDetailSystem(int id)
        {
            var list = await _adminServices.GetOrderDetailAsync(id);
            return Json(list);
        }
        // Khuyễn Mãi
        [HttpGet]
        [Route("/admin/get-all-khuyen-mai")]
        public IActionResult GetAllKhuyenMai()
        {
            var list = _adminServices.GetAllKhuyenMai(); 
            return Json(list);
        }
        [HttpGet]
        [Route("/admin/get-khuyen-mai/{id}")]
        public JsonResult GetByIdKhuyenMai(int id)
        {
            var km = _adminServices.GetByIdKhuyenMai(id);
            if (km == null) return Json(new { success = false, message = "Không tìm thấy" });
            return Json(km);
        }
        [HttpGet]
        [Route("/admin/get-list-san-pham")]
        public IActionResult GetListSanPham()
        {
            try
            {
                var products = _productsServices.GetAll();
                return Json(products);
            }
            catch (Exception ex)
            {
                return Json(new { error = true, message = ex.Message });
            }
        }
        [HttpPost]
        [Route("/admin/create-khuyen-mai")]
        public JsonResult CreateKhuyenMai(KhuyenMai model)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return Json(new
                {
                    success = false,
                    message = "Dữ liệu không hợp lệ",
                    errors = errors
                });
            }

            bool result = _adminServices.CreateKhuyenMai(model, out string message);

            return Json(new
            {
                success = result,
                message = message
            });
        }
        [HttpPost]
        [Route("/admin/update-khuyen-mai/{id}")]
        public JsonResult Update(int id, KhuyenMai model)
        {
            if (!ModelState.IsValid) return Json(new { success = false, message = "Dữ liệu không hợp lệ" });
            bool result = _adminServices.UpdateKhuyenMai(id, model, out string msg);
            return Json(new { success = result, message = msg });
        }

        [HttpDelete]
        [Route("/admin/delete-khuyen-mai/{id}")]
        public JsonResult Delete(int id)
        {
            bool result = _adminServices.DeleteKhuyenMai(id, out string msg);
            return Json(new { success = result, message = msg });
        }

    }
}
