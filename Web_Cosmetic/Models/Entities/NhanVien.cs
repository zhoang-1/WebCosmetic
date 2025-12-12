using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Web_Cosmetic.Models.Entities
{
    [Table("NHANVIEN")]
    public class NhanVien
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaNhanVien { get; set; }

        [Required]
        [StringLength(100)]
        public string HoTen { get; set; }

        [StringLength(100)]
        public string Email { get; set; }

        [StringLength(15)]
        public string SoDienThoai { get; set; }
        public string DiaChi { get; set; }

        [StringLength(50)]
        public string ChucVu { get; set; }

        [Column(TypeName = "decimal(15,2)")]
        public decimal? LuongCoBan { get; set; }

        [Column(TypeName = "date")]
        public DateTime? NgayVaoLam { get; set; }
        public bool TrangThai { get; set; } = true;
        public DateTime NgayTao { get; set; } = DateTime.Now;
        public TaiKhoan TaiKhoan { get; set; }
    }
}
