using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Web_Cosmetic.Models.Entities
{
    [Table("DANHMUC")]
    public class DanhMuc
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaDanhMuc { get; set; }
        [Required]
        [StringLength(100)]
        public string TenDanhMuc { get; set; }
        public string MoTa { get; set; }
        public int? DanhMucCha { get; set; }
        public bool TrangThai { get; set; } = true;
        public DateTime NgayTao { get; set; } = DateTime.Now;
        // Quan hệ tự tham chiếu (Self-referencing)
        [ForeignKey(nameof(DanhMucCha))]
        public virtual DanhMuc DanhMucChaObj { get; set; }
        public virtual ICollection<DanhMuc> DanhMucCon { get; set; }
        public virtual ICollection<SanPham> SanPhams { get; set; }
    }
}
