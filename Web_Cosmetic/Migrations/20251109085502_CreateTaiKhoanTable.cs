using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Web_Cosmetic.Migrations
{
    /// <inheritdoc />
    public partial class CreateTaiKhoanTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
    name: "TAIKHOAN",
    columns: table => new
    {
        TenDangNhap = table.Column<string>(maxLength: 100, nullable: false),
        MatKhau = table.Column<string>(maxLength: 255, nullable: false),
        HoVaTen = table.Column<string>(maxLength: 200, nullable: false),
        Email = table.Column<string>(maxLength: 100, nullable: false),
        VaiTro = table.Column<string>(maxLength: 50, nullable: false, defaultValue: "User"),
        MaKhachHang = table.Column<int>(nullable: true),
        MaNhanVien = table.Column<int>(nullable: true)
    },
    constraints: table =>
    {
        table.PrimaryKey("PK_TAIKHOAN", x => x.TenDangNhap);
        table.ForeignKey(
        name: "FK_TAIKHOAN_KHACHHANG",
        column: x => x.MaKhachHang,
        principalTable: "KHACHHANG",
        principalColumn: "MaKhachHang",
        onDelete: ReferentialAction.Restrict);

        table.ForeignKey(
            name: "FK_TAIKHOAN_NHANVIEN",
            column: x => x.MaNhanVien,
            principalTable: "NHANVIEN",
            principalColumn: "MaNhanVien",
            onDelete: ReferentialAction.Restrict);
        });

    }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TAIKHOAN");
        }
    }
}
