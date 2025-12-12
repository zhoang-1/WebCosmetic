using Web_Cosmetic.Models.Entities;
using Web_Cosmetic.Models.ViewModels;

namespace Web_Cosmetic.Services.Interfaces
{
    public interface IAdminServices
    {
        Task<List<KhachHangVM>> GetCustomerAsync();
        Task<List<HoaDon>> GetAllOrderAsync();
        Task<List<ChiTietHoaDon>> GetOrderDetailAsync(int id);
        //Task<List<ChiTietHoaDon>> GetInvoceDetailAsync();
        //Task<List<NhanVien>> GetNhanVienAsync();
        IEnumerable<KhuyenMai> GetAllKhuyenMai();
        KhuyenMai GetByIdKhuyenMai(int id);
        bool CreateKhuyenMai(KhuyenMai model, out string message);
        bool UpdateKhuyenMai(int id,KhuyenMai model, out string message);
        bool DeleteKhuyenMai(int id, out string message);
    }
}
