using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Web_Cosmetic.Models.Entities;
using Web_Cosmetic.Models.ViewModels;
using Web_Cosmetic.Services;
using Web_Cosmetic.Services.Interfaces;

namespace Web_Cosmetic.Controllers
{
    public class AdminProductsController : Controller
    {
        public readonly IProductsServices _productsService;
        public readonly ICosmeticServices _cosmeticServices;
        public AdminProductsController(IProductsServices productsService, ICosmeticServices cosmeticServices)
        {
            _productsService = productsService;
            _cosmeticServices = cosmeticServices;
        }
        [Route("/admin/sanpham")]
        
        public async Task<IActionResult> SanPhamAdmin()
        {
            var list = await _productsService.GetAllAsync();
            return View(list);
        }
        [HttpGet]
        public async Task<IActionResult> GetDanhMucThuongHieu()
        {
            var data = new
            {
                DanhMucs = await _productsService.GetDanhMucsAsync(),
                ThuongHieus = await _productsService.GetThuongHieusAsync()
            };
            return Json(data);
        }
        [HttpGet]
        [Route("/admin/get-san-pham/{id}")]
        public JsonResult GetByIdKhuyenMai(int id)
        {
            var sp = _productsService.GetById(id);
            if (sp == null) return Json(new { success = false, message = "Không tìm thấy" });
            return Json(sp);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<JsonResult> Create([FromForm] SanPhamCreateVm vm)
        {
            try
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
                        message = string.Join(" | ", errors)
                    });
                }

                // Map sang entity
                var model = new SanPham
                {
                    TenSanPham = vm.TenSanPham,
                    GiaNhap = vm.GiaNhap,
                    GiaBan = vm.GiaBan,
                    SoLuongTon = vm.SoLuongTon,
                    MaDanhMuc = vm.MaDanhMuc,
                    MaThuongHieu = vm.MaThuongHieu,
                    SKU = vm.SKU,
                    Barcode = vm.Barcode,
                    TrongLuong = vm.TrongLuong,
                    DonViTinh = vm.DonViTinh,
                    XuatXu = vm.XuatXu,
                    ThanhPhan = vm.ThanhPhan,
                    HuongDanSuDung = vm.HuongDanSuDung,
                    MoTa = vm.MoTa
                };

                await _productsService.AddAsync(model);

                if (vm.HinhAnhFiles != null && vm.HinhAnhFiles.Count > 0)
                {
                    await _productsService.SaveSanPhamImagesAsync(model.MaSanPham, vm.HinhAnhFiles);
                }

                return Json(new
                {
                    success = true,
                    message = "Thêm sản phẩm thành công"
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Lỗi server: " + ex.InnerException?.Message + " | " + ex.Message
                });
            }
        }
        [HttpPut] // hoặc [HttpPut]
        [Route("/admin/update-san-pham/{id}")]
        public JsonResult Update(int id, [FromForm] SanPhamCreateVm vm)
        {
            try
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
                        message = string.Join(" | ", errors)
                    });
                }

                // Map từ VM sang entity
                var model = new SanPham
                {
                    TenSanPham = vm.TenSanPham,
                    GiaNhap = vm.GiaNhap,
                    GiaBan = vm.GiaBan,
                    SoLuongTon = vm.SoLuongTon,
                    MaDanhMuc = vm.MaDanhMuc,
                    MaThuongHieu = vm.MaThuongHieu,
                    SKU = vm.SKU,
                    Barcode = vm.Barcode,
                    TrongLuong = vm.TrongLuong,
                    DonViTinh = vm.DonViTinh,
                    XuatXu = vm.XuatXu,
                    ThanhPhan = vm.ThanhPhan,
                    HuongDanSuDung = vm.HuongDanSuDung,
                    MoTa = vm.MoTa
                };

                // Gọi service update
                bool success = _productsService.UpdateSanPham(id, model, vm.HinhAnhFiles, out string msg);

                return Json(new { success = success, message = msg });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Lỗi server: " + ex.InnerException?.Message + " | " + ex.Message
                });
            }
        }


        [HttpDelete]
        [Route("/admin/delete-san-pham/{id}")]
        public JsonResult Delete(int id)
        {
            bool result = _productsService.DeleteSanPham(id, out string msg);
            return Json(new { success = result, message = msg });
        }


    }
}
