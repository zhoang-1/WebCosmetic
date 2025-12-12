using Microsoft.EntityFrameworkCore;
using Web_Cosmetic.Models.EF;
using Web_Cosmetic.Models.Entities;
using Web_Cosmetic.Services.Interfaces;

namespace Web_Cosmetic.Services
{
    public class ProductsServices : IProductsServices
    {
        private readonly ApplicationDbContext _context;
        public ProductsServices(ApplicationDbContext context)
        {
            _context = context;
        }
        public IEnumerable<SanPham> GetAll()
        {
            return _context.SanPhams
                           .Where(sp => sp.TrangThai == true)
                           .OrderByDescending(sp => sp.NgayCapNhat)
                           .ToList();
        }

        public SanPham GetById(int id)
        {
            return _context.SanPhams
                 .Include(p => p.ThuongHieu)
                   .Include(p => p.HinhAnhSanPhams)  // quan trọng
                .FirstOrDefault(sp => sp.MaSanPham == id && sp.TrangThai == true);
        }

        public IEnumerable<SanPham> GetNewProducts(int top)
        {
            return _context.SanPhams
                           .Where(sp => sp.TrangThai == true)
                           .OrderByDescending(sp => sp.NgayTao)
                           .Include(km => km.KhuyenMais)
                           .Take(top)
                           .ToList();
        }
        public async Task<List<SanPham>> GetAllAsync()
        {
            return await _context.SanPhams
                .Where(sp => sp.TrangThai == true)
                .Include(x => x.DanhMuc)
                .Include(x => x.ThuongHieu)
                .ToListAsync();
        }
        public async Task<SanPham> GetByIdAsync(int id)
        {
            return await _context.SanPhams
                .Include(x => x.DanhMuc)
                .Include(x => x.ThuongHieu)
                .FirstOrDefaultAsync(x => x.MaSanPham == id);
        }
        public async Task<SanPham> AddAsync(SanPham sanPham)
        {
            sanPham.NgayTao = DateTime.Now;
            sanPham.NgayCapNhat = DateTime.Now;
            _context.SanPhams.Add(sanPham);
            await _context.SaveChangesAsync();
            return sanPham; // TRẢ VỀ object có MaSanPham
        }
        // Lấy danh sách danh mục
        public async Task<List<DanhMuc>> GetDanhMucsAsync()
        {
            return await _context.DanhMucs
       .Select(x => new DanhMuc
       {
           MaDanhMuc = x.MaDanhMuc,
           TenDanhMuc = x.TenDanhMuc
       })
       .ToListAsync();
        }

        // Lấy danh sách thương hiệu
        public async Task<List<ThuongHieu>> GetThuongHieusAsync()
        {
            return await _context.ThuongHieus
       .Select(x => new ThuongHieu
       {
           MaThuongHieu = x.MaThuongHieu,
           TenThuongHieu = x.TenThuongHieu
       })
       .ToListAsync();
        }
        public async Task SaveSanPhamImagesAsync(int maSanPham, List<IFormFile> files)
        {
            // Tạo thư mục nếu chưa có
            string folderPath = Path.Combine("wwwroot", "images", "sanpham");
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            // Danh sách đường dẫn ảnh
            List<string> listPaths = new List<string>();

            // Lưu từng ảnh
            foreach (var file in files)
            {
                var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
                var path = Path.Combine(folderPath, fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                var img = new HinhAnhSanPham
                {
                    MaSanPham = maSanPham,
                    DuongDan = "/images/sanpham/" + fileName
                };

                _context.HinhAnhSanPhams.Add(img);

                // Thêm vào list ảnh
                listPaths.Add(img.DuongDan);
            }

            // Lưu toàn bộ ảnh
            await _context.SaveChangesAsync();

            // Gán ảnh đầu tiên làm ảnh đại diện
            var sp = await _context.SanPhams.FindAsync(maSanPham);
            if (sp != null && listPaths.Count > 0)
            {
                sp.HinhAnh = listPaths.First();
                await _context.SaveChangesAsync();
            }
        }
        // lấy ra danh sách dựa theo tên danh mục "skin-care"
        public IEnumerable<SanPham> GetDanhMucSkinCareAll()
        {
            return _context.SanPhams
                           .Include(sp => sp.DanhMuc) // Quan trọng để join bảng danh mục
                           .Where(sp => sp.TrangThai == true
                                     && sp.DanhMuc.TenDanhMuc == "Chăm sóc da")
                           .OrderByDescending(sp => sp.NgayCapNhat)
                           .ToList();
        }
        // lấy ra danh sách dựa theo tên danh mục "make up"
        public IEnumerable<SanPham> GetDanhMucMakeUpAll()
        {
            return _context.SanPhams
                           .Include(sp => sp.DanhMuc) // Quan trọng để join bảng danh mục
                           .Where(sp => sp.TrangThai == true
                                     && sp.DanhMuc.TenDanhMuc == "Trang điểm")
                           .OrderByDescending(sp => sp.NgayCapNhat)
                           .ToList();
        }
        // lấy ra danh sách dựa theo tên danh mục "mask"
        public IEnumerable<SanPham> GetDanhMucMaskAll()
        {
            return _context.SanPhams
                           .Include(sp => sp.DanhMuc) // Quan trọng để join bảng danh mục
                           .Where(sp => sp.TrangThai == true
                                     && sp.DanhMuc.TenDanhMuc == "Mặt lạ")
                           .OrderByDescending(sp => sp.NgayCapNhat)
                           .ToList();
        }
        // update sản phẩm
        public bool UpdateSanPham(int id, SanPham model, List<IFormFile> hinhAnhFiles, out string message)
        {
            try
            {
                var existing = _context.SanPhams
                    .Include(sp => sp.HinhAnhSanPhams) // include để thêm ảnh mới
                    .FirstOrDefault(sp => sp.MaSanPham == id);

                if (existing == null)
                {
                    message = "Không tìm thấy sản phẩm!";
                    return false;
                }

                // Cập nhật các trường
                existing.TenSanPham = model.TenSanPham;
                existing.GiaNhap = model.GiaNhap;
                existing.GiaBan = model.GiaBan;
                existing.SoLuongTon = model.SoLuongTon;
                existing.MaDanhMuc = model.MaDanhMuc; // sửa cho đúng khóa ngoại
                existing.MaThuongHieu = model.MaThuongHieu;
                existing.SKU = model.SKU;
                existing.Barcode = model.Barcode;
                existing.TrongLuong = model.TrongLuong;
                existing.DonViTinh = model.DonViTinh;
                existing.XuatXu = model.XuatXu;
                existing.ThanhPhan = model.ThanhPhan;
                existing.HuongDanSuDung = model.HuongDanSuDung;
                existing.MoTa = model.MoTa;

                // Xử lý upload ảnh mới
                if (hinhAnhFiles != null && hinhAnhFiles.Any())
                {
                    foreach (var file in hinhAnhFiles)
                    {
                        if (file.Length > 0)
                        {
                            // Tạo tên file mới
                            var fileName = $"{Guid.NewGuid()}_{file.FileName}";
                            var filePath = Path.Combine("wwwroot/images/sanpham", fileName);

                            // Lưu file vào server
                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                file.CopyTo(stream);
                            }

                            // Thêm vào danh sách HinhAnhSanPhams
                            existing.HinhAnhSanPhams.Add(new HinhAnhSanPham
                            {
                                MaSanPham = id,
                                DuongDan = "/images/sanpham/" + fileName
                            });
                        }
                    }
                }

                _context.SaveChanges();

                message = "Cập nhật sản phẩm thành công!";
                return true;
            }
            catch (Exception ex)
            {
                message = $"Lỗi khi cập nhật sản phẩm: {ex.Message}";
                return false;
            }
        }

        // delete sản phẩm
        public bool DeleteSanPham(int id, out string message)
        {
            try
            {
                var item = _context.SanPhams.Find(id);
                if (item == null)
                {
                    message = "Không tìm thấy Sản phẩm!";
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
