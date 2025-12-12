using Web_Cosmetic.Models.Entities;

namespace Web_Cosmetic.Models.ViewModels
{
    public class KhachHangVM
    {
        public int MaKhachHang { get; set; }
        public string HoTen { get; set; }
        public string Email { get; set; }
        public string SoDienThoai { get; set; }
        public string DiaChi { get; set; }
        public DateTime? NgaySinh { get; set; }
        public string GioiTinh { get; set; }
        public int DiemTichLuy { get; set; }
        public DateTime NgayDangKy { get; set; }
        public bool TrangThai { get; set; }
        public decimal TongTienDaMua { get; set; }
        public int TongSoHoaDon { get; set; }
        public string HangThanhVien { get; set; }

        // Constructor để dễ dàng map từ entity
        public KhachHangVM() { }

        public KhachHangVM(KhachHang khachHang, decimal tongTienDaMua = 0, int tongSoHoaDon = 0)
        {
            MaKhachHang = khachHang.MaKhachHang;
            HoTen = khachHang.HoTen;
            Email = khachHang.Email;
            SoDienThoai = khachHang.SoDienThoai;
            DiaChi = khachHang.DiaChi;
            NgaySinh = khachHang.NgaySinh;
            GioiTinh = khachHang.GioiTinh;
            DiemTichLuy = khachHang.DiemTichLuy;
            NgayDangKy = khachHang.NgayDangKy;
            TrangThai = khachHang.TrangThai;
            TongTienDaMua = tongTienDaMua;
            TongSoHoaDon = tongSoHoaDon;
            HangThanhVien = TinhHangThanhVien(DiemTichLuy);
        }

        private string TinhHangThanhVien(int diemTichLuy)
        {
            if (diemTichLuy >= 1000) return "VIP";
            if (diemTichLuy >= 500) return "Premium";
            return "Basic";
        }
    }
}