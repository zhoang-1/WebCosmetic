using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Web_Cosmetic.Models.Entities
{
    [Table("THUONGHIEU")]
    public class ThuongHieu
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaThuongHieu { get; set; }
        [Required]
        [StringLength(100)]
        public string TenThuongHieu { get; set; }
        [StringLength(50)]
        public string QuocGia { get; set; }
        public string MoTa { get; set; }
        [StringLength(255)]
        public string? Logo { get; set; }
        public bool TrangThai { get; set; } = true;
        public DateTime NgayTao { get; set; } = DateTime.Now;
        public virtual ICollection<SanPham> SanPhams { get; set; }
    }
}
