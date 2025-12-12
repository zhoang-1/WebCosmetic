using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Web_Cosmetic.Models.Entities;

namespace Web_Cosmetic.Models.Entities
{
    [Table("CHITIETHOADON")]
    public class ChiTietHoaDon
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaChiTiet { get; set; }

        [Required]
        public int MaHoaDon { get; set; }

        [Required]
        public int MaSanPham { get; set; }

        [Required]
        public int SoLuong { get; set; }

        [Required]
        [Column(TypeName = "decimal(15,2)")]
        public decimal DonGia { get; set; }

        // Trường tính toán (không map, vì SQL đã tự tính)
        [NotMapped]
        public decimal ThanhTien => SoLuong * DonGia;

        //  Quan hệ
        [ForeignKey("MaHoaDon")]
        public virtual HoaDon HoaDon { get; set; }

        [ForeignKey("MaSanPham")]
        public virtual SanPham SanPham { get; set; }

    }
}
