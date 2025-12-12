using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Web_Cosmetic.Models.Entities
{
    [Table("TAIKHOAN")]
    public class TaiKhoan
    {
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
        public string HoVaTen { get; set; }
        public string Email { get; set; }
        public string? VaiTro { get; set; }

        // Liên kết 1-1 đến các bảng người dùng cụ thể
        public int? MaKhachHang { get; set; }
        public KhachHang KhachHang { get; set; }

        public int? MaNhanVien { get; set; }
        public NhanVien NhanVien { get; set; }
    }
}
