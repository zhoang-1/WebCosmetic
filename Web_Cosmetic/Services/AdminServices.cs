using Microsoft.EntityFrameworkCore;
using Web_Cosmetic.Models.EF;
using Web_Cosmetic.Models.Entities;
using Web_Cosmetic.Models.ViewModels;
using Web_Cosmetic.Services.Interfaces;

namespace Web_Cosmetic.Services
{
    public class AdminServices : IAdminServices
    {
        private readonly ApplicationDbContext _context;
        public AdminServices(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<KhachHangVM>> GetCustomerAsync()
        {
            try
            {
                var khachHangs = await _context.KhachHangs
                    .Include(kh => kh.HoaDons)
                    //.Where(kh => kh.TrangThai)
                    .Select(kh => new KhachHangVM
                    {
                        MaKhachHang = kh.MaKhachHang,
                        HoTen = kh.HoTen ?? "Không có tên",
                        Email = kh.Email ?? "Không có email",
                        SoDienThoai = kh.SoDienThoai ?? "Không có SĐT",
                        DiaChi = kh.DiaChi ?? "Chưa có địa chỉ",
                        NgaySinh = kh.NgaySinh,
                        GioiTinh = kh.GioiTinh ?? "không rõ",
                        NgayDangKy = kh.NgayDangKy,
                        DiemTichLuy = kh.DiemTichLuy,
                        TrangThai = kh.TrangThai == true,
                        TongTienDaMua = (kh.HoaDons != null)
                                        ? kh.HoaDons.Where(hd => hd.TrangThaiDonHang == "Hoàn thành")
                                        .Sum(hd => (decimal?)hd.TongTien) ?? 0 : 0,
                        TongSoHoaDon = kh.HoaDons != null ? kh.HoaDons.Count : 0,
                        HangThanhVien = kh.DiemTichLuy >= 1000 ? "VIP" :
                                       kh.DiemTichLuy >= 500 ? "Premium" : "Basic"
                    })
                    .ToListAsync();

                return khachHangs;
            }
            catch (Exception ex)
            {

                return new List<KhachHangVM>();
            }
        }
        public async Task<List<HoaDon>> GetAllOrderAsync()
        {
            return await _context.HoaDons
                .Include(hd => hd.KhachHang)
                .Include(hd => hd.NhanVien)
                .AsNoTracking()
                .ToListAsync();
        }
        public async Task<List<ChiTietHoaDon>> GetOrderDetailAsync(int id)
        {
            return await _context.ChiTietHoaDons
                .Include(h => h.HoaDon)
                    .ThenInclude(hd => hd.KhachHang)
                .Include(ct => ct.SanPham)
                .Where(ct => ct.MaHoaDon == id)   // Lọc tất cả chi tiết cùng hóa đơn
                .ToListAsync();
        }
        // Lấy tất cả khuyến mãi
        public IEnumerable<KhuyenMai> GetAllKhuyenMai()
        {
            return _context.KhuyenMais
                           .Include(km => km.SanPham)
                           .Where(km => km.TrangThai == true)
                           .OrderByDescending(km => km.NgayTao)
                           .ToList();
        }
        public KhuyenMai GetByIdKhuyenMai(int id)
        {
            return _context.KhuyenMais
                .FirstOrDefault(km => km.MaKhuyenMai == id);
        }

        public bool CreateKhuyenMai(KhuyenMai model, out string message)
        {
            try
            {
                model.NgayTao = DateTime.Now;
                model.TrangThai = true;

                _context.KhuyenMais.Add(model);
                _context.SaveChanges();

                message = "Thêm khuyến mãi thành công!";
                return true;
            }
            catch (Exception ex)
            {
                message = ex.InnerException?.Message ?? ex.Message;
                return false;
            }
        }

        public bool UpdateKhuyenMai(int id, KhuyenMai model, out string message)
        {
            try
            {
                var existing = _context.KhuyenMais.FirstOrDefault(km => km.MaKhuyenMai == id);
                if (existing == null)
                {
                    message = "Không tìm thấy khuyến mãi!";
                    return false;
                }

                // Cập nhật các trường
                existing.TenKhuyenMai = model.TenKhuyenMai;
                existing.MaSanPham = model.MaSanPham;
                existing.LoaiKhuyenMai = model.LoaiKhuyenMai;
                existing.GiaTri = model.GiaTri;
                existing.SoLuong = model.SoLuong;
                existing.NgayBatDau = model.NgayBatDau;
                existing.NgayKetThuc = model.NgayKetThuc;
                existing.TrangThai = model.TrangThai;

                _context.SaveChanges();

                message = "Cập nhật khuyến mãi thành công!";
                return true;
            }
            catch (Exception ex)
            {
                message = $"Lỗi khi cập nhật khuyến mãi: {ex.Message}";
                return false;
            }
        }


        public bool DeleteKhuyenMai(int id, out string message)
        {
            try
            {
                var item = _context.KhuyenMais.Find(id);
                if (item == null)
                {
                    message = "Không tìm thấy khuyến mãi!";
                    return false;
                }

                item.TrangThai = false;
                _context.SaveChanges();

                message = "Xóa thành công!";
                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return false;
            }
        }
    }
}
