namespace Web_Cosmetic.Models.ViewModels
{
    public class SanPhamCreateVm
    {
        public string TenSanPham { get; set; }
        public decimal GiaNhap { get; set; }
        public decimal GiaBan { get; set; }
        public int SoLuongTon { get; set; }

        public int MaDanhMuc { get; set; }
        public int MaThuongHieu { get; set; }

        public string SKU { get; set; }
        public string Barcode { get; set; }
        public decimal? TrongLuong { get; set; }
        public string DonViTinh { get; set; }
        public string XuatXu { get; set; }
        public string ThanhPhan { get; set; }
        public string HuongDanSuDung { get; set; }
        public string MoTa { get; set; }

        public List<IFormFile> HinhAnhFiles { get; set; }
    }
}
