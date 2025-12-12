using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Web_Cosmetic.Models.Entities
{
    [Table("KHACHHANG")]
    public class KhachHang
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaKhachHang { get; set; }
        [Required]
        [StringLength(100)]
        public string HoTen { get; set; }
        [StringLength(100)]
        public string Email { get; set; }
        [StringLength(15)]
        public string? SoDienThoai { get; set; }
        public string? DiaChi { get; set; }
        [Column(TypeName = "date")]
        public DateTime? NgaySinh { get; set; }
        [Required]
        [Column(TypeName = "varchar(10)")]
        public string GioiTinh { get; set; } // 'NAM', 'NU', 'KHAC'
        public int DiemTichLuy { get; set; } = 0;
        public DateTime NgayDangKy { get; set; } = DateTime.Now;
        public bool TrangThai { get; set; } = true;
        public TaiKhoan TaiKhoan { get; set; }
        public virtual ICollection<DanhGia> DanhGias { get; set; } = new HashSet<DanhGia>();
        public virtual ICollection<HoaDon> HoaDons { get; set; } = new HashSet<HoaDon>();
    }
}
