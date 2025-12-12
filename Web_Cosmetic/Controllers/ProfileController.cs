using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Web_Cosmetic.Controllers;
using Web_Cosmetic.Models.ViewModels;
using Web_Cosmetic.Services;
using Web_Cosmetic.Services.Interfaces;

[Authorize] // chỉ những user đã login mới vào được
public class ProfileController : Controller
{
    private readonly ICosmeticServices _cosmeticServices;
    public ProfileController(ICosmeticServices cosmeticServices)
    {
        _cosmeticServices = cosmeticServices;
    }

    [Route("/profile")]
    public IActionResult Index()
    {
        // Lấy username đã login (TenDangNhap)
        var username = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (username == null)
            return Redirect("/account/login");

        // Lấy tài khoản theo username
        var account = _cosmeticServices.GetAccountByUsername(username);
        if (account == null)
            return Redirect("/account/login");

        // Lấy mã khách hàng từ tài khoản
        int maKH = account.MaKhachHang ?? 0;
        if (maKH == 0)
            return Redirect("/account/login");

        // Lấy thông tin khách hàng
        var kh = _cosmeticServices.GetCustomerById(maKH);
        if (kh == null)
            return Redirect("/account/login");

        // Lấy thống kê
        decimal tongTien = _cosmeticServices.GetTongTienDaMua(maKH);
        int tongHD = _cosmeticServices.GetTongSoHoaDon(maKH);

        // Tạo ViewModel
        var model = new KhachHangVM(kh, tongTien, tongHD);

        return View(model);
    }

}
