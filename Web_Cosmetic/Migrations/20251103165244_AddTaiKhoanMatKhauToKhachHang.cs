using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Web_Cosmetic.Migrations
{
    /// <inheritdoc />
    public partial class AddTaiKhoanMatKhauToKhachHang : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AnhDaiDien",
                table: "KHACHHANG");

            migrationBuilder.DropColumn(
                name: "MatKhau",
                table: "KHACHHANG");

            migrationBuilder.DropColumn(
                name: "TaiKhoan",
                table: "KHACHHANG");
        }
    }
}
