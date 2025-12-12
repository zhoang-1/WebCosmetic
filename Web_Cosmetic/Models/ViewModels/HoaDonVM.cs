namespace Web_Cosmetic.Models.ViewModels
{
    public class HoaDonVM
    {
        public int MaHoaDon { get; set; }
        public int? MaKhachHang { get; set; }
        public decimal TongTien { get; set; } = 0;
        public decimal GiamGia { get; set; } = 0;
        public decimal ThanhTien { get; set; } = 0;
        public string PhuongThucThanhToan { get; set; }
        public string TrangThaiDonHang { get; set; }
        
    }
}
