using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Web_Cosmetic.Models.Entities
{
    [Table("HINHANHSANPHAM")]
    public class HinhAnhSanPham
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaHinhAnhSanPham { get; set; }
        [Required]
        [StringLength(255)]
        public string DuongDan { get; set; }
        public int? MaSanPham { get; set; }
        [ForeignKey(nameof(MaSanPham))]
        public SanPham SanPham { get; set; }
    }

}

