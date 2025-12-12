using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Web_Cosmetic.Helpers;
using Web_Cosmetic.Models.Entities;
using Web_Cosmetic.Services.Interfaces;

namespace Web_Cosmetic.Controllers
{
    public class AccountController : Controller
    {
        private readonly ICosmeticServices _cosmeticServices;
        public AccountController(ICosmeticServices cosmeticServices)
        {
            _cosmeticServices = cosmeticServices;
        }
        [Route("/account/login")]
        public IActionResult Login()
        {
            return View();
        }
        [Route("/account/register")]
        public IActionResult Register()
        {
            return View();
        }
        

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<JsonResult> LoginToSystem(string username, string password)
        {
            try
            {
                var account = _cosmeticServices.Login(username, password);
                if (account != null)
                {
                    var claims = new List<Claim>();
                    claims.Add(new Claim(ClaimTypes.Name, account.HoVaTen));
                    claims.Add(new Claim(ClaimTypes.Email, account.Email));
                    claims.Add(new Claim(ClaimTypes.NameIdentifier, account.TenDangNhap));
                    claims.Add(new Claim(ClaimTypes.Role, account.VaiTro));
                    claims.Add(new Claim("MaKhachHang", account.MaKhachHang.ToString()));
                    var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                        new ClaimsPrincipal(claimsIdentity));

                    return Json(new { status = WebConstants.SUCCESS });
                }
                else
                {
                    return Json(new { status = WebConstants.ERROR, message = "Tài khoản hoặc mật khẩu không chính xác." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { status = WebConstants.ERROR, message = "Lỗi đăng nhập", error = ex.ToString() });
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<JsonResult> ForgotPasswordSystem(string email)
        {
            try
            {
                var user =await _cosmeticServices.GetUserByEmail(email);
                
                if (user != null)
                {
                    var claims = new List<Claim>();
                    claims.Add(new Claim(ClaimTypes.Email, user.Email));
                    
                    
                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(claimsIdentity));
                }
                return Json(new
                {
                    status = "success",
                    message = "Email hợp lệ. Vui lòng kiểm tra hộp thư để đặt lại mật khẩu."
                });
            }
            catch (Exception ex)
            {
                return Json(new { status = WebConstants.ERROR, message = "Không Tìm thấy email", error = ex.ToString() });
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<JsonResult> RegisterSystem(string hovaten, string username, string email, string password)
        {
            try
            {
                // 🔹 Kiểm tra email đã tồn tại chưa
                var existingEmail =await _cosmeticServices.GetUserByEmail(email);
                if (existingEmail != null)
                {
                    return Json(new { status = WebConstants.ERROR, message = "Email này đã được sử dụng!" });
                }

                // 🔹 Kiểm tra username đã tồn tại chưa
                var existingUsername = await _cosmeticServices.GetUserByUsername(username);
                if (existingUsername != null)
                {
                    return Json(new { status = WebConstants.ERROR, message = "Tên đăng nhập đã tồn tại!" });
                }

                // 🔹 Tiến hành tạo tài khoản mới
                var newUser = await _cosmeticServices.Register(hovaten, username, email, password);

                if (newUser != null)
                {
                    var claims = new List<Claim>();
                    claims.Add(new Claim(ClaimTypes.Name, newUser.HoVaTen));
                    claims.Add(new Claim(ClaimTypes.NameIdentifier, newUser.TenDangNhap));
                    claims.Add(new Claim(ClaimTypes.Email, newUser.Email));
                    claims.Add(new Claim(ClaimTypes.Role, "User"));

                    var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                    await HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        new ClaimsPrincipal(claimsIdentity)
                    );

                    return Json(new { status = WebConstants.SUCCESS, message = "Đăng ký thành công!" });
                }
                else
                {
                    return Json(new { status = WebConstants.ERROR, message = "Không thể tạo tài khoản. Vui lòng thử lại." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { status = WebConstants.ERROR, message = "Lỗi đăng ký", error = ex.ToString() });
            }
        }


        // Đăng xuất
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            try
            {
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                // Chuyển thẳng về trang chủ
                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                // Nếu muốn hiển thị lỗi, bạn có thể redirect về một trang lỗi
                TempData["LogoutError"] = "Lỗi đăng xuất: " + ex.Message;
                return RedirectToAction("Index", "Home");
            }
        }


    }
}
