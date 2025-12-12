using Web_Cosmetic.Models.Entities;

namespace Web_Cosmetic.Helpers
{
    public static class ProductHelpers
    {
        public static string GetProductStatusClass(this SanPham sp)
        {
            if (!sp.TrangThai) return "status-inactive";
            if (sp.SoLuongTon == 0) return "status-out";
            return "status-active";
        }

        public static string GetProductStatusText(this SanPham sp)
        {
            if (!sp.TrangThai) return "Ngừng kinh doanh";
            if (sp.SoLuongTon == 0) return "Hết hàng";
            return "Còn hàng";
        }

        public static string GetStockStatusClass(int soLuongTon)
        {
            if (soLuongTon == 0) return "stock-out";
            if (soLuongTon < 5) return "stock-low";
            return "stock-normal";
        }
    }
}
