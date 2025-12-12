using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Web_Cosmetic.Models.Entities
{
    [Table("HOADON")]
    public class HoaDon
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaHoaDon { get; set; }
        public int? MaKhachHang { get; set; }
        public int? MaNhanVien { get; set; }
        [Column(TypeName = "decimal(15,2)")]
        public decimal TongTien { get; set; } = 0;

        [Column(TypeName = "decimal(15,2)")]
        public decimal GiamGia { get; set; } = 0;

        [Column(TypeName = "decimal(15,2)")]
        public decimal ThanhTien { get; set; } = 0;

        [Column(TypeName = "varchar(20)")]
        public string PhuongThucThanhToan { get; set; } // TIENMAT, CHUYENKHOAN, THE

        [Column(TypeName = "varchar(20)")]
        public string TrangThaiDonHang { get; set; } // CHO_XAC_NHAN, DA_XAC_NHAN, DANG_GIAO, HOAN_THANH, HUY
        public string? GhiChu { get; set; }
        public DateTime NgayTao { get; set; } = DateTime.Now;

        // Khóa ngoại
        [ForeignKey("MaKhachHang")]
        public virtual KhachHang KhachHang { get; set; }

        [ForeignKey("MaNhanVien")]
        public virtual NhanVien NhanVien { get; set; }
        public virtual ICollection<ChiTietHoaDon> ChiTietHoaDons { get; set; }
    }
}
