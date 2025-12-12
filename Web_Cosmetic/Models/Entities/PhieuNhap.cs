using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Web_Cosmetic.Models.Entities
{
    [Table("PHIEUNHAP")]
    public class PhieuNhap
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaPhieuNhap { get; set; }
        public int? MaNhaCungCap { get; set; }
        public int? MaNhanVien { get; set; }

        [Column(TypeName = "decimal(15,2)")]
        public decimal TongTien { get; set; } = 0;
        public string GhiChu { get; set; }
        public DateTime NgayNhap { get; set; } = DateTime.Now;
        // khóa ngoại
        [ForeignKey("MaNhaCungCap")]
        public NhaCungCap NhaCungCap { get; set; }

        [ForeignKey("MaNhanVien")]
        public NhanVien NhanVien { get; set; }  
        public ICollection<ChiTietPhieuNhap> ChiTietPhieuNhaps { get; set; }

    }
}
