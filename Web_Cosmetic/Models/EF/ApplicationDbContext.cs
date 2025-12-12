using Microsoft.EntityFrameworkCore;
using Web_Cosmetic.Models.Entities;

namespace Web_Cosmetic.Models.EF
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        public DbSet<DanhMuc> DanhMucs { get; set; }
        public DbSet<ThuongHieu> ThuongHieus { get; set; }
        public DbSet<SanPham> SanPhams { get; set; }
        public DbSet<KhuyenMai> KhuyenMais { get; set; }
        public DbSet<KhachHang> KhachHangs { get; set; }
        public DbSet<NhanVien> NhanViens { get; set; }
        public DbSet<HoaDon> HoaDons { get; set; }
        public DbSet<NhaCungCap> NhaCungCaps { get; set; }
        public DbSet<PhieuNhap> PhieuNhaps { get; set; }
        public DbSet<ChiTietPhieuNhap> ChiTietPhieuNhaps { get; set; }
        public DbSet<DanhGia> DanhGias { get; set; }
        public DbSet<TaiKhoan> TaiKhoans { get; set; }
        public DbSet<ChiTietHoaDon> ChiTietHoaDons { get; set; }
        public DbSet<HinhAnhSanPham> HinhAnhSanPhams { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Cấu Hình Cho DanhMuc
            modelBuilder.Entity<DanhMuc>(entity =>
            {
                // Đặt tên bảng (nếu chưa được ánh xạ bằng [Table])
                entity.ToTable("DANHMUC");

                // Khóa chính
                entity.HasKey(e => e.MaDanhMuc);

                // Thuộc tính
                entity.Property(e => e.TenDanhMuc)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(e => e.MoTa)
                    .HasMaxLength(500); // gợi ý thêm độ dài cho cột mô tả

                entity.Property(e => e.TrangThai)
                    .HasDefaultValue(true);

                entity.Property(e => e.NgayTao)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                // Cấu hình quan hệ tự tham chiếu (self-reference)
                entity.HasOne(e => e.DanhMucChaObj)
                    .WithMany(e => e.DanhMucCon)
                    .HasForeignKey(e => e.DanhMucCha)
                    .OnDelete(DeleteBehavior.Restrict); // tránh vòng lặp xóa vô hạn

            });

            // Cấu Hình cho Thương Hiệu
            modelBuilder.Entity<ThuongHieu>(entity =>
            {
                entity.ToTable("THUONGHIEU");

                entity.HasKey(e => e.MaThuongHieu);

                entity.Property(e => e.TenThuongHieu)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(e => e.QuocGia)
                    .HasMaxLength(50);

                entity.Property(e => e.MoTa)
                    .HasColumnType("nvarchar(max)");

                entity.Property(e => e.Logo)
                    .HasMaxLength(255);

                entity.Property(e => e.TrangThai)
                    .HasDefaultValue(true);

                entity.Property(e => e.NgayTao)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                // Quan hệ 1-N giữa ThuongHieu và SanPham
                entity.HasMany(e => e.SanPhams)
                      .WithOne(p => p.ThuongHieu)
                      .HasForeignKey(p => p.MaThuongHieu)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // cấu hình cho sản phẩm
            modelBuilder.Entity<SanPham>(entity =>
            {
                entity.ToTable("SANPHAM");

                //  Khóa chính
                entity.HasKey(e => e.MaSanPham);

                //  Thuộc tính cơ bản
                entity.Property(e => e.TenSanPham)
                    .HasMaxLength(200)
                    .IsRequired();

                entity.Property(e => e.MoTa)
                    .HasColumnType("nvarchar(max)");

                entity.Property(e => e.ThanhPhan)
                    .HasColumnType("nvarchar(max)");

                entity.Property(e => e.HuongDanSuDung)
                    .HasColumnType("nvarchar(max)");

                entity.Property(e => e.XuatXu)
                    .HasMaxLength(50);

                entity.Property(e => e.DonViTinh)
                    .HasMaxLength(20);

                entity.Property(e => e.SKU)
                    .HasMaxLength(50);

                entity.Property(e => e.Barcode)
                    .HasMaxLength(100);

                entity.Property(e => e.HinhAnh)
                    .HasMaxLength(255);

                //  Các kiểu decimal chính xác
                entity.Property(e => e.TrongLuong)
                    .HasColumnType("decimal(10,2)");

                entity.Property(e => e.GiaNhap)
                    .HasColumnType("decimal(15,2)")
                    .IsRequired();

                entity.Property(e => e.GiaBan)
                    .HasColumnType("decimal(15,2)")
                    .IsRequired();

                // Cấu hình mặc định
                entity.Property(e => e.TrangThai)
                    .HasDefaultValue(true);

                entity.Property(e => e.NgayTao)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(e => e.NgayCapNhat)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(e => e.SoLuongTon)
                    .HasDefaultValue(0);

                // Quan hệ với DANHMUC (1 DanhMuc có nhiều SanPham)
                entity.HasOne(e => e.DanhMuc)
                    .WithMany(d => d.SanPhams)
                    .HasForeignKey(e => e.MaDanhMuc)
                    .OnDelete(DeleteBehavior.Restrict);

                //  Quan hệ với THUONGHIEU (1 ThuongHieu có nhiều SanPham)
                entity.HasOne(e => e.ThuongHieu)
                    .WithMany(t => t.SanPhams)
                    .HasForeignKey(e => e.MaThuongHieu)
                    .OnDelete(DeleteBehavior.Restrict);

                //  Quan hệ với DANHGIA (1 SanPham có nhiều DanhGia)
                entity.HasMany(e => e.DanhGias)
                    .WithOne(d => d.SanPham)
                    .HasForeignKey(d => d.MaSanPham)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasMany(e => e.HinhAnhSanPhams)
                    .WithOne(d => d.SanPham)
                    .HasForeignKey(d => d.MaHinhAnhSanPham)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Cấu Hình cho khuyễn mãi
            modelBuilder.Entity<KhuyenMai>(entity =>
            {
                entity.ToTable("KHUYENMAI");

                //  Khóa chính
                entity.HasKey(e => e.MaKhuyenMai);

                //  Thuộc tính cơ bản
                entity.Property(e => e.TenKhuyenMai)
                    .HasMaxLength(200)
                    .IsRequired();

                entity.Property(e => e.LoaiKhuyenMai)
                    .HasColumnType("varchar(20)")
                    .IsRequired();

                entity.Property(e => e.GiaTri)
                    .HasColumnType("decimal(10,2)");

                entity.Property(e => e.NgayBatDau)
                    .IsRequired();

                entity.Property(e => e.NgayKetThuc)
                    .IsRequired();

                entity.Property(e => e.SoLuong)
                    .HasDefaultValue(null);

                entity.Property(e => e.TrangThai)
                    .HasDefaultValue(true);

                entity.Property(e => e.NgayTao)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                //  Quan hệ 1-N giữa SanPham và KhuyenMai Một sản phẩm có thể có nhiều khuyến mãi
                entity.HasOne(e => e.SanPham)
                    .WithMany(p => p.KhuyenMais)
                    .HasForeignKey(e => e.MaSanPham)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Cascade); // Khi xóa sản phẩm → xóa luôn khuyến mãi
            });

            // Cấu Hình cho khách Hàng
            modelBuilder.Entity<KhachHang>(entity =>
            {
                entity.ToTable("KHACHHANG");

                //  Khóa chính
                entity.HasKey(e => e.MaKhachHang);

                //  Thuộc tính cơ bản
                entity.Property(e => e.HoTen)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(e => e.Email)
                    .HasMaxLength(100);

                entity.Property(e => e.SoDienThoai)
                    .HasMaxLength(15);

                entity.Property(e => e.DiaChi)
                    .HasMaxLength(255);

                entity.Property(e => e.GioiTinh)
                    .HasColumnType("varchar(10)")
                    .IsRequired();

                entity.Property(e => e.DiemTichLuy)
                    .HasDefaultValue(0);

                entity.Property(e => e.NgayDangKy)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(e => e.TrangThai)
                    .HasDefaultValue(true);

                //  1-1: Khách hàng ↔ Tài khoản
                entity.HasOne(e => e.TaiKhoan)
                    .WithOne(t => t.KhachHang)
                    .HasForeignKey<TaiKhoan>(t => t.MaKhachHang)
                    .OnDelete(DeleteBehavior.Cascade);

                //  1-N: Khách hàng ↔ Đánh giá
                entity.HasMany(e => e.DanhGias)
                    .WithOne(d => d.KhachHang)
                    .HasForeignKey(d => d.MaKhachHang)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasMany(e => e.HoaDons)
                    .WithOne(d => d.KhachHang)
                    .HasForeignKey(d => d.MaKhachHang)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // cấu hình cho nhân viên
            modelBuilder.Entity<NhanVien>(entity =>
            {
                entity.ToTable("NHANVIEN");

                //  Khóa chính
                entity.HasKey(e => e.MaNhanVien);

                // Thuộc tính cơ bản
                entity.Property(e => e.HoTen)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(e => e.Email)
                    .HasMaxLength(100);

                entity.Property(e => e.SoDienThoai)
                    .HasMaxLength(15);

                entity.Property(e => e.DiaChi)
                    .HasMaxLength(255);

                entity.Property(e => e.ChucVu)
                    .HasMaxLength(50);

                entity.Property(e => e.LuongCoBan)
                    .HasColumnType("decimal(15,2)");

                entity.Property(e => e.NgayVaoLam)
                    .HasColumnType("date");

                entity.Property(e => e.TrangThai)
                    .HasDefaultValue(true);

                entity.Property(e => e.NgayTao)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                //  1-1: Nhân viên ↔ Tài khoản
                entity.HasOne(e => e.TaiKhoan)
                    .WithOne(t => t.NhanVien)
                    .HasForeignKey<TaiKhoan>(t => t.MaNhanVien)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // cấu hình hóa đơn

            modelBuilder.Entity<HoaDon>(entity =>
            {
                entity.ToTable("HOADON");

                //  Khóa chính
                entity.HasKey(e => e.MaHoaDon);

                //  Các cột cơ bản
                entity.Property(e => e.TongTien)
                    .HasColumnType("decimal(15,2)")
                    .HasDefaultValue(0);

                entity.Property(e => e.GiamGia)
                    .HasColumnType("decimal(15,2)")
                    .HasDefaultValue(0);

                entity.Property(e => e.ThanhTien)
                    .HasColumnType("decimal(15,2)")
                    .HasDefaultValue(0);

                entity.Property(e => e.PhuongThucThanhToan)
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.TrangThaiDonHang)
                    .HasColumnType("varchar(20)");

                entity.Property(e => e.GhiChu)
                    .HasMaxLength(500);

                entity.Property(e => e.NgayTao)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                //  Quan hệ: Hóa đơn - Khách hàng (Nhiều hóa đơn thuộc về 1 khách hàng)
                entity.HasOne(e => e.KhachHang)
                    .WithMany()
                    .HasForeignKey(e => e.MaKhachHang)
                    .OnDelete(DeleteBehavior.SetNull);

                //  Quan hệ: Hóa đơn - Nhân viên (Nhiều hóa đơn do 1 nhân viên xử lý)
                entity.HasOne(e => e.NhanVien)
                    .WithMany()
                    .HasForeignKey(e => e.MaNhanVien)
                    .OnDelete(DeleteBehavior.SetNull);
            });
            // Cấu Hình cho chi tiết hóa đơn
            modelBuilder.Entity<ChiTietHoaDon>(entity =>
            {
                entity.ToTable("CHITIETHOADON");

                //  Khóa chính
                entity.HasKey(e => e.MaChiTiet);

                //  Thuộc tính
                entity.Property(e => e.MaHoaDon)
                    .IsRequired();

                entity.Property(e => e.MaSanPham)
                    .IsRequired();

                entity.Property(e => e.SoLuong)
                    .IsRequired();

                entity.Property(e => e.DonGia)
                    .HasColumnType("decimal(15,2)")
                    .IsRequired();

                //  Thiết lập quan hệ: Chi tiết hóa đơn ↔ Hóa đơn
                entity.HasOne(e => e.HoaDon)
                    .WithMany() // hoặc .WithMany(h => h.ChiTietHoaDons) nếu bạn có ICollection<ChiTietHoaDon> trong HoaDon
                    .HasForeignKey(e => e.MaHoaDon)
                    .OnDelete(DeleteBehavior.Cascade);

                //  Thiết lập quan hệ: Chi tiết hóa đơn ↔ Sản phẩm
                entity.HasOne(e => e.SanPham)
                    .WithMany() // hoặc .WithMany(p => p.ChiTietHoaDons) nếu bạn có ICollection<ChiTietHoaDon> trong SanPham
                    .HasForeignKey(e => e.MaSanPham)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // cấu hình cho nhà cung cấp 
            modelBuilder.Entity<NhaCungCap>(entity =>
            {
                entity.ToTable("NHACUNGCAP");

                //  Khóa chính
                entity.HasKey(e => e.MaNhaCungCap);

                //  Thuộc tính
                entity.Property(e => e.TenNhaCungCap)
                    .HasMaxLength(200)
                    .IsRequired();

                entity.Property(e => e.SoDienThoai)
                    .HasMaxLength(15);

                entity.Property(e => e.Email)
                    .HasMaxLength(100);

                entity.Property(e => e.DiaChi)
                    .HasMaxLength(255);

                entity.Property(e => e.MaSoThue)
                    .HasMaxLength(50);

                entity.Property(e => e.TrangThai)
                    .HasDefaultValue(true);

                entity.Property(e => e.NgayTao)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.HasMany(e => e.PhieuNhaps)
                    .WithOne(p => p.NhaCungCap)
                    .HasForeignKey(p => p.MaNhaCungCap)
                    .OnDelete(DeleteBehavior.Restrict);

            });

            // cấu hình cho phiếu nhập
            modelBuilder.Entity<PhieuNhap>(entity =>
            {
                entity.ToTable("PHIEUNHAP");

                //  Khóa chính
                entity.HasKey(e => e.MaPhieuNhap);

                //  Thuộc tính cơ bản
                entity.Property(e => e.TongTien)
                    .HasColumnType("decimal(15,2)")
                    .HasDefaultValue(0);

                entity.Property(e => e.GhiChu)
                    .HasMaxLength(500);

                entity.Property(e => e.NgayNhap)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                //  Quan hệ: PhieuNhap vs NhaCungCap (nhiều - 1)
                entity.HasOne(e => e.NhaCungCap)
                    .WithMany() // hoặc .WithMany(n => n.PhieuNhaps) nếu có ICollection<PhieuNhap> trong NhaCungCap
                    .HasForeignKey(e => e.MaNhaCungCap)
                    .OnDelete(DeleteBehavior.SetNull);

                //  Quan hệ: PhieuNhap vs NhanVien (nhiều - 1)
                entity.HasOne(e => e.NhanVien)
                    .WithMany() // hoặc .WithMany(n => n.PhieuNhaps) nếu có ICollection<PhieuNhap> trong NhanVien
                    .HasForeignKey(e => e.MaNhanVien)
                    .OnDelete(DeleteBehavior.SetNull);

                // Quan hệ: PhieuNhap vs ChiTietPhieuNhap (1 - nhiều)
                entity.HasMany(e => e.ChiTietPhieuNhaps)
                    .WithOne(ct => ct.PhieuNhap)
                    .HasForeignKey(ct => ct.MaPhieuNhap)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // cấu hình cho chi tiết phiếu nhập
            modelBuilder.Entity<ChiTietPhieuNhap>(entity =>
            {
                entity.ToTable("CHITIETPHIEUNHAP");

                //  Khóa chính
                entity.HasKey(e => e.MaChiTiet);

                //  Cấu hình thuộc tính
                entity.Property(e => e.SoLuong)
                    .IsRequired();

                entity.Property(e => e.DonGia)
                    .HasColumnType("decimal(15,2)")
                    .IsRequired();

                //  Quan hệ: ChiTietPhieuNhap vs PhieuNhap (nhiều - 1)
                entity.HasOne(e => e.PhieuNhap)
                    .WithMany(p => p.ChiTietPhieuNhaps)
                    .HasForeignKey(e => e.MaPhieuNhap)
                    .OnDelete(DeleteBehavior.Cascade); // Khi xóa phiếu nhập thì chi tiết cũng bị xóa

                //  Quan hệ: ChiTietPhieuNhap vs SanPham (nhiều - 1)
                entity.HasOne(e => e.SanPham)
                    .WithMany() // hoặc .WithMany(s => s.ChiTietPhieuNhaps) nếu bạn có ICollection trong SanPham
                    .HasForeignKey(e => e.MaSanPham)
                    .OnDelete(DeleteBehavior.Restrict); // Không cho xóa sản phẩm khi còn chi tiết nhập
            });

            // Cấu Hình cho đánh giá
            modelBuilder.Entity<DanhGia>(entity =>
            {
                entity.ToTable("DANHGIA");

                //  Khóa chính
                entity.HasKey(e => e.MaDanhGia);

                //  Cấu hình thuộc tính
                entity.Property(e => e.SoSao)
                    .IsRequired()
                    .HasColumnType("tinyint");

                entity.Property(e => e.NoiDung)
                    .HasColumnType("text");

                entity.Property(e => e.TrangThai)
                    .HasDefaultValue(true);

                entity.Property(e => e.NgayTao)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                //  Quan hệ DanhGia vs SanPham (nhiều - 1)
                entity.HasOne(e => e.SanPham)
                    .WithMany(p => p.DanhGias)
                    .HasForeignKey(e => e.MaSanPham)
                    .OnDelete(DeleteBehavior.Cascade);

                // Quan hệ DanhGia vs KhachHang (nhiều - 1)
                entity.HasOne(e => e.KhachHang)
                    .WithMany(k => k.DanhGias)
                    .HasForeignKey(e => e.MaKhachHang)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Cấu hình cho Tài Khoản
            modelBuilder.Entity<TaiKhoan>(entity =>
            {
                // Khóa chính là TenDangNhap
                entity.HasKey(e => e.TenDangNhap);

                entity.Property(e => e.TenDangNhap)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(e => e.MatKhau)
                    .HasMaxLength(255)
                    .IsRequired();

                entity.Property(e => e.HoVaTen)
                    .HasMaxLength(200)
                    .IsRequired();

                entity.Property(e => e.Email)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(e => e.VaiTro)
                    .HasMaxLength(50)
                    .HasDefaultValue("User")
                    .IsRequired();

                // Quan hệ 1-1 tới KhachHang
                entity.HasOne(e => e.KhachHang)
                    .WithOne(k => k.TaiKhoan)
                    .HasForeignKey<TaiKhoan>(e => e.MaKhachHang)
                    .OnDelete(DeleteBehavior.Restrict);

                // Quan hệ 1-1 tới NhanVien
                entity.HasOne(e => e.NhanVien)
                    .WithOne(n => n.TaiKhoan)
                    .HasForeignKey<TaiKhoan>(e => e.MaNhanVien)
                    .OnDelete(DeleteBehavior.Restrict);
            });
            
            modelBuilder.Entity<HinhAnhSanPham>(entity =>
            {
                entity.HasKey(e => e.MaHinhAnhSanPham);

                entity.Property(e => e.DuongDan)
                    .HasMaxLength(255)
                    .IsRequired(false);

                entity.HasOne(e => e.SanPham)
                    .WithMany(s => s.HinhAnhSanPhams)
                    .HasForeignKey(e => e.MaSanPham)
                    .IsRequired(false)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
