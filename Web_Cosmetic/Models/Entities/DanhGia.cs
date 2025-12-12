using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Web_Cosmetic.Models.Entities
{
    [Table("DANHGIA")]
    public class DanhGia
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaDanhGia { get; set; }

        [Required]
        public int MaSanPham { get; set; }

        [Required]
        public int MaKhachHang { get; set; }

        [Required]
        [Range(1, 5, ErrorMessage = "Số sao phải nằm trong khoảng từ 1 đến 5.")]
        public byte SoSao { get; set; }

        public string NoiDung { get; set; }

        public bool TrangThai { get; set; } = true;

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public DateTime NgayTao { get; set; } = DateTime.Now;

        //  Quan hệ
        [ForeignKey("MaSanPham")]
        public SanPham SanPham { get; set; }

        [ForeignKey("MaKhachHang")]
        public KhachHang KhachHang { get; set; }
    }
}
