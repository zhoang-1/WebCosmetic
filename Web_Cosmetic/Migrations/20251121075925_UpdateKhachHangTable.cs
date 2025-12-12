using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Web_Cosmetic.Migrations
{
    /// <inheritdoc />
    public partial class UpdateKhachHangTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "KhachHangMaKhachHang",
                table: "HOADON",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_HOADON_KhachHangMaKhachHang",
                table: "HOADON",
                column: "KhachHangMaKhachHang");

            migrationBuilder.AddForeignKey(
                name: "FK_HOADON_KHACHHANG_KhachHangMaKhachHang",
                table: "HOADON",
                column: "KhachHangMaKhachHang",
                principalTable: "KHACHHANG",
                principalColumn: "MaKhachHang");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HOADON_KHACHHANG_KhachHangMaKhachHang",
                table: "HOADON");

            migrationBuilder.DropIndex(
                name: "IX_HOADON_KhachHangMaKhachHang",
                table: "HOADON");

            migrationBuilder.DropColumn(
                name: "KhachHangMaKhachHang",
                table: "HOADON");
        }
    }
}
