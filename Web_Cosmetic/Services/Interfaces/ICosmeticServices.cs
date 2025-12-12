using Web_Cosmetic.Models.Entities;

namespace Web_Cosmetic.Services.Interfaces
{
    public interface ICosmeticServices
    {
        TaiKhoan Login(string username, string password);
        Task<TaiKhoan> Register(string hovaten, string username, string email, string password);
        Task<TaiKhoan> GetUserByEmail(string email);
        Task<TaiKhoan> GetUserByUsername(string username);
        TaiKhoan GetByUsername(string username);
        TaiKhoan GetAccountByUsername(string username);
        KhachHang GetCustomerById(int id);
        decimal GetTongTienDaMua(int maKH);
        int GetTongSoHoaDon(int maKH);
    }
}