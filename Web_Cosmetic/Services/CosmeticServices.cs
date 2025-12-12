using Microsoft.EntityFrameworkCore;
using Web_Cosmetic.Models.EF;
using Web_Cosmetic.Models.Entities;
using Web_Cosmetic.Models.Enums;
using Web_Cosmetic.Services.Interfaces;

namespace Web_Cosmetic.Services
{
    public class CosmeticServices : ICosmeticServices
    {
        private readonly ApplicationDbContext _context;
        public CosmeticServices(ApplicationDbContext context)
        {
            _context = context;
        }
        public TaiKhoan Login(string username, string password)
        {
            try
            {
                // Lấy user theo username
                var user = _context.TaiKhoans
                    .SingleOrDefault(t => t.TenDangNhap == username.ToLower().Trim());

                // Nếu không tìm thấy user, trả về null
                if (user == null)
                    return null;

                // So sánh mật khẩu nhập với hash trong DB
                bool isValid = BCrypt.Net.BCrypt.Verify(password, user.MatKhau);

                if (isValid)
                    return user; // mật khẩu đúng
                else
                    return null; // mật khẩu sai
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ Lỗi login: " + ex.Message);
                return null;
            }
        }

        public async Task<TaiKhoan> Register(string hovaten, string username, string email, string password)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Hash mật khẩu
                var hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);

                // Tạo KhachHang
                var khachHang = new KhachHang
                {
                    HoTen = hovaten,
                    Email = email,
                    GioiTinh = "Không",
                    NgayDangKy = DateTime.Now,
                    TrangThai = true,
                    
                    
                };
                _context.KhachHangs.Add(khachHang);
                await _context.SaveChangesAsync();

                // Tạo TaiKhoan
                var taiKhoan = new TaiKhoan
                {
                    HoVaTen = hovaten,
                    TenDangNhap = username,
                    Email = email,
                    MatKhau = hashedPassword,
                    MaKhachHang = khachHang.MaKhachHang // nếu có FK
                };
                _context.TaiKhoans.Add(taiKhoan);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                return taiKhoan;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<TaiKhoan> GetUserByEmail(string email)
        {
            try
            {
                return await _context.TaiKhoans.FirstOrDefaultAsync(t => t.Email == email.ToLower().Trim());
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public async Task<TaiKhoan> GetUserByUsername(string username)
        {
            try
            {
                return await _context.TaiKhoans.FirstOrDefaultAsync(t => t.TenDangNhap == username.ToLower().Trim());
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public TaiKhoan GetByUsername(string username)
        {
            try
            {
                return _context.TaiKhoans
                       .Include(u => u.KhachHang) // nếu muốn lấy thông tin khách hàng
                        .SingleOrDefault(u => u.TenDangNhap == username);
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public TaiKhoan GetAccountByUsername(string username)
        {
            return _context.TaiKhoans
                .FirstOrDefault(t => t.TenDangNhap == username);
        }

        public KhachHang GetCustomerById(int id)
        {
            return _context.KhachHangs.FirstOrDefault(k => k.MaKhachHang == id);
        }

        public decimal GetTongTienDaMua(int maKH)
        {
            return _context.HoaDons
                .Where(h => h.MaKhachHang == maKH)
                .Sum(h => (decimal?)h.TongTien) ?? 0;
        }

        public int GetTongSoHoaDon(int maKH)
        {
            return _context.HoaDons.Count(h => h.MaKhachHang == maKH);
        }

        
    }
}
