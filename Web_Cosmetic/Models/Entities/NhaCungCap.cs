using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Web_Cosmetic.Models.Entities
{
    [Table("NHACUNGCAP")]
    public class NhaCungCap
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaNhaCungCap { get; set; }

        [Required]
        [StringLength(200)]
        public string TenNhaCungCap { get; set; }

        [StringLength(15)]
        public string SoDienThoai { get; set; }

        [StringLength(100)]
        [EmailAddress]
        public string Email { get; set; }

        public string DiaChi { get; set; }

        [StringLength(50)]
        public string MaSoThue { get; set; }

        public bool TrangThai { get; set; } = true;

        public DateTime NgayTao { get; set; } = DateTime.Now;
        public ICollection<PhieuNhap> PhieuNhaps { get; set; }
    }
}
