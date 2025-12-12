using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Web_Cosmetic.Migrations
{
    /// <inheritdoc />
    public partial class CreateChiTietHoaDon : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CHITIETPHIEUNHAP_SANPHAM_MaSanPham",
                table: "CHITIETPHIEUNHAP");

            migrationBuilder.DropForeignKey(
                name: "FK_DANHGIA_KHACHHANG_MaKhachHang",
                table: "DANHGIA");

            migrationBuilder.DropForeignKey(
                name: "FK_KHUYENMAI_SANPHAM_MaSanPham",
                table: "KHUYENMAI");

            migrationBuilder.DropIndex(
                name: "IX_SANPHAM_SKU",
                table: "SANPHAM");

            migrationBuilder.DropIndex(
                name: "IX_NHANVIEN_Email",
                table: "NHANVIEN");

            migrationBuilder.DropIndex(
                name: "IX_KHACHHANG_Email",
                table: "KHACHHANG");

            migrationBuilder.DropColumn(
                name: "AnhDaiDien",
                table: "KHACHHANG");

            migrationBuilder.DropColumn(
                name: "MatKhau",
                table: "KHACHHANG");

            migrationBuilder.DropColumn(
                name: "TaiKhoan",
                table: "KHACHHANG");

            migrationBuilder.AlterColumn<decimal>(
                name: "TongTien",
                table: "PHIEUNHAP",
                type: "decimal(15,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(15,2)");

            migrationBuilder.AlterColumn<DateTime>(
                name: "NgayNhap",
                table: "PHIEUNHAP",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<string>(
                name: "GhiChu",
                table: "PHIEUNHAP",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "NhaCungCapMaNhaCungCap",
                table: "PHIEUNHAP",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DiaChi",
                table: "NHANVIEN",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "DiaChi",
                table: "NHACUNGCAP",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "DiaChi",
                table: "KHACHHANG",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<decimal>(
                name: "TongTien",
                table: "HOADON",
                type: "decimal(15,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(15,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "ThanhTien",
                table: "HOADON",
                type: "decimal(15,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(15,2)");

            migrationBuilder.AlterColumn<DateTime>(
                name: "NgayTao",
                table: "HOADON",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<decimal>(
                name: "GiamGia",
                table: "HOADON",
                type: "decimal(15,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(15,2)");

            migrationBuilder.AlterColumn<string>(
                name: "GhiChu",
                table: "HOADON",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "MoTa",
                table: "DANHMUC",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<bool>(
                name: "TrangThai",
                table: "DANHGIA",
                type: "bit",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<string>(
                name: "NoiDung",
                table: "DANHGIA",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<DateTime>(
                name: "NgayTao",
                table: "DANHGIA",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.CreateTable(
                name: "CHITIETHOADON",
                columns: table => new
                {
                    MaChiTiet = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaHoaDon = table.Column<int>(type: "int", nullable: false),
                    MaSanPham = table.Column<int>(type: "int", nullable: false),
                    SoLuong = table.Column<int>(type: "int", nullable: false),
                    DonGia = table.Column<decimal>(type: "decimal(15,2)", nullable: false),
                    HoaDonMaHoaDon = table.Column<int>(type: "int", nullable: true),
                    SanPhamMaSanPham = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CHITIETHOADON", x => x.MaChiTiet);
                    table.ForeignKey(
                        name: "FK_CHITIETHOADON_HOADON_HoaDonMaHoaDon",
                        column: x => x.HoaDonMaHoaDon,
                        principalTable: "HOADON",
                        principalColumn: "MaHoaDon");
                    table.ForeignKey(
                        name: "FK_CHITIETHOADON_HOADON_MaHoaDon",
                        column: x => x.MaHoaDon,
                        principalTable: "HOADON",
                        principalColumn: "MaHoaDon",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CHITIETHOADON_SANPHAM_MaSanPham",
                        column: x => x.MaSanPham,
                        principalTable: "SANPHAM",
                        principalColumn: "MaSanPham",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CHITIETHOADON_SANPHAM_SanPhamMaSanPham",
                        column: x => x.SanPhamMaSanPham,
                        principalTable: "SANPHAM",
                        principalColumn: "MaSanPham");
                });

            migrationBuilder.CreateTable(
                name: "TAIKHOAN",
                columns: table => new
                {
                    TenDangNhap = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MatKhau = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    HoVaTen = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NgaySinh = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GioiTinh = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VaiTro = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MaKhachHang = table.Column<int>(type: "int", nullable: true),
                    MaNhanVien = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TAIKHOAN", x => x.TenDangNhap);
                    table.ForeignKey(
                        name: "FK_TAIKHOAN_KHACHHANG_MaKhachHang",
                        column: x => x.MaKhachHang,
                        principalTable: "KHACHHANG",
                        principalColumn: "MaKhachHang",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TAIKHOAN_NHANVIEN_MaNhanVien",
                        column: x => x.MaNhanVien,
                        principalTable: "NHANVIEN",
                        principalColumn: "MaNhanVien",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PHIEUNHAP_NhaCungCapMaNhaCungCap",
                table: "PHIEUNHAP",
                column: "NhaCungCapMaNhaCungCap");

            migrationBuilder.CreateIndex(
                name: "IX_CHITIETHOADON_HoaDonMaHoaDon",
                table: "CHITIETHOADON",
                column: "HoaDonMaHoaDon");

            migrationBuilder.CreateIndex(
                name: "IX_CHITIETHOADON_MaHoaDon",
                table: "CHITIETHOADON",
                column: "MaHoaDon");

            migrationBuilder.CreateIndex(
                name: "IX_CHITIETHOADON_MaSanPham",
                table: "CHITIETHOADON",
                column: "MaSanPham");

            migrationBuilder.CreateIndex(
                name: "IX_CHITIETHOADON_SanPhamMaSanPham",
                table: "CHITIETHOADON",
                column: "SanPhamMaSanPham");

            migrationBuilder.CreateIndex(
                name: "IX_TAIKHOAN_MaKhachHang",
                table: "TAIKHOAN",
                column: "MaKhachHang",
                unique: true,
                filter: "[MaKhachHang] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_TAIKHOAN_MaNhanVien",
                table: "TAIKHOAN",
                column: "MaNhanVien",
                unique: true,
                filter: "[MaNhanVien] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_CHITIETPHIEUNHAP_SANPHAM_MaSanPham",
                table: "CHITIETPHIEUNHAP",
                column: "MaSanPham",
                principalTable: "SANPHAM",
                principalColumn: "MaSanPham",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DANHGIA_KHACHHANG_MaKhachHang",
                table: "DANHGIA",
                column: "MaKhachHang",
                principalTable: "KHACHHANG",
                principalColumn: "MaKhachHang",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_KHUYENMAI_SANPHAM_MaSanPham",
                table: "KHUYENMAI",
                column: "MaSanPham",
                principalTable: "SANPHAM",
                principalColumn: "MaSanPham",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PHIEUNHAP_NHACUNGCAP_NhaCungCapMaNhaCungCap",
                table: "PHIEUNHAP",
                column: "NhaCungCapMaNhaCungCap",
                principalTable: "NHACUNGCAP",
                principalColumn: "MaNhaCungCap");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CHITIETPHIEUNHAP_SANPHAM_MaSanPham",
                table: "CHITIETPHIEUNHAP");

            migrationBuilder.DropForeignKey(
                name: "FK_DANHGIA_KHACHHANG_MaKhachHang",
                table: "DANHGIA");

            migrationBuilder.DropForeignKey(
                name: "FK_KHUYENMAI_SANPHAM_MaSanPham",
                table: "KHUYENMAI");

            migrationBuilder.DropForeignKey(
                name: "FK_PHIEUNHAP_NHACUNGCAP_NhaCungCapMaNhaCungCap",
                table: "PHIEUNHAP");

            migrationBuilder.DropTable(
                name: "CHITIETHOADON");

            migrationBuilder.DropTable(
                name: "TAIKHOAN");

            migrationBuilder.DropIndex(
                name: "IX_PHIEUNHAP_NhaCungCapMaNhaCungCap",
                table: "PHIEUNHAP");

            migrationBuilder.DropColumn(
                name: "NhaCungCapMaNhaCungCap",
                table: "PHIEUNHAP");

            migrationBuilder.AlterColumn<decimal>(
                name: "TongTien",
                table: "PHIEUNHAP",
                type: "decimal(15,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(15,2)",
                oldDefaultValue: 0m);

            migrationBuilder.AlterColumn<DateTime>(
                name: "NgayNhap",
                table: "PHIEUNHAP",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "CURRENT_TIMESTAMP");

            migrationBuilder.AlterColumn<string>(
                name: "GhiChu",
                table: "PHIEUNHAP",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "DiaChi",
                table: "NHANVIEN",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<string>(
                name: "DiaChi",
                table: "NHACUNGCAP",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<string>(
                name: "DiaChi",
                table: "KHACHHANG",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255);

            migrationBuilder.AddColumn<string>(
                name: "AnhDaiDien",
                table: "KHACHHANG",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MatKhau",
                table: "KHACHHANG",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TaiKhoan",
                table: "KHACHHANG",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<decimal>(
                name: "TongTien",
                table: "HOADON",
                type: "decimal(15,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(15,2)",
                oldDefaultValue: 0m);

            migrationBuilder.AlterColumn<decimal>(
                name: "ThanhTien",
                table: "HOADON",
                type: "decimal(15,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(15,2)",
                oldDefaultValue: 0m);

            migrationBuilder.AlterColumn<DateTime>(
                name: "NgayTao",
                table: "HOADON",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "CURRENT_TIMESTAMP");

            migrationBuilder.AlterColumn<decimal>(
                name: "GiamGia",
                table: "HOADON",
                type: "decimal(15,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(15,2)",
                oldDefaultValue: 0m);

            migrationBuilder.AlterColumn<string>(
                name: "GhiChu",
                table: "HOADON",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "MoTa",
                table: "DANHMUC",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<bool>(
                name: "TrangThai",
                table: "DANHGIA",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: true);

            migrationBuilder.AlterColumn<string>(
                name: "NoiDung",
                table: "DANHGIA",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<DateTime>(
                name: "NgayTao",
                table: "DANHGIA",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "CURRENT_TIMESTAMP");

            migrationBuilder.CreateIndex(
                name: "IX_SANPHAM_SKU",
                table: "SANPHAM",
                column: "SKU",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_NHANVIEN_Email",
                table: "NHANVIEN",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_KHACHHANG_Email",
                table: "KHACHHANG",
                column: "Email",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_CHITIETPHIEUNHAP_SANPHAM_MaSanPham",
                table: "CHITIETPHIEUNHAP",
                column: "MaSanPham",
                principalTable: "SANPHAM",
                principalColumn: "MaSanPham",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DANHGIA_KHACHHANG_MaKhachHang",
                table: "DANHGIA",
                column: "MaKhachHang",
                principalTable: "KHACHHANG",
                principalColumn: "MaKhachHang",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_KHUYENMAI_SANPHAM_MaSanPham",
                table: "KHUYENMAI",
                column: "MaSanPham",
                principalTable: "SANPHAM",
                principalColumn: "MaSanPham",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
