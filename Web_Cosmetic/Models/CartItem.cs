namespace Web_Cosmetic.Models
{
    public class CartItem
    {
        public int MaSanPham { get; set; }
        public string TenSanPham { get; set; }
        public string ThuongHieu { get; set; }
        public string DuongDanAnh { get; set; }
        public decimal GiaBan { get; set; }
        public decimal GiaCu { get; set; }
        public int SoLuong { get; set; }
        public decimal ThanhTien => GiaBan * SoLuong;
    }
}
