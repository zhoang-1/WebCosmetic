using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Web_Cosmetic.Models.Entities
{
    [Table("CHITIETPHIEUNHAP")]
    public class ChiTietPhieuNhap
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaChiTiet { get; set; }

        [Required]
        public int MaPhieuNhap { get; set; }

        [Required]
        public int MaSanPham { get; set; }

        [Required]
        public int SoLuong { get; set; }

        [Required]
        [Column(TypeName = "decimal(15,2)")]
        public decimal DonGia { get; set; }

        // Không lưu vào DB (vì SQL tự tính toán)
        [NotMapped]
        public decimal ThanhTien => SoLuong * DonGia;

        // 🔗 Quan hệ
        [ForeignKey("MaPhieuNhap")]
        public PhieuNhap PhieuNhap { get; set; }

        [ForeignKey("MaSanPham")]
        public SanPham SanPham { get; set; }
    }
}
