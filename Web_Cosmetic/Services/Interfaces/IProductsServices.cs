using Web_Cosmetic.Models.Entities;

namespace Web_Cosmetic.Services.Interfaces
{
    public interface IProductsServices
    {
        IEnumerable<SanPham> GetAll();
        SanPham GetById(int id);
        IEnumerable<SanPham> GetNewProducts(int top);
        Task<List<SanPham>> GetAllAsync();
        Task<SanPham> GetByIdAsync(int id);
        Task<SanPham> AddAsync(SanPham sanPham);
        Task<List<DanhMuc>> GetDanhMucsAsync();
        Task<List<ThuongHieu>> GetThuongHieusAsync();
       Task SaveSanPhamImagesAsync(int maSanPham, List<IFormFile> files);
        IEnumerable<SanPham> GetDanhMucSkinCareAll();
        IEnumerable<SanPham> GetDanhMucMakeUpAll();
        IEnumerable<SanPham> GetDanhMucMaskAll();
        bool UpdateSanPham(int id, SanPham model, List<IFormFile> hinhAnhFiles, out string message);
        bool DeleteSanPham(int id, out string message);
    }
}
