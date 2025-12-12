using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Web_Cosmetic.Models.Entities
{
    [Table("SANPHAM")]
    public class SanPham
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaSanPham { get; set; }

        [Required]
        [StringLength(200)]
        public string TenSanPham { get; set; }

        // Khóa ngoại (bắt buộc)
        [Required]
        public int MaDanhMuc { get; set; }

        [ForeignKey(nameof(MaDanhMuc))]
        public virtual DanhMuc DanhMuc { get; set; }  // Không đặt [Required] ở đây

        [Required]
        public int MaThuongHieu { get; set; }

        [ForeignKey(nameof(MaThuongHieu))]
        public virtual ThuongHieu ThuongHieu { get; set; }  // Không đặt [Required] ở đây

        // Các thuộc tính khác
        public string MoTa { get; set; }
        public string ThanhPhan { get; set; }
        public string HuongDanSuDung { get; set; }

        [StringLength(50)]
        public string XuatXu { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? TrongLuong { get; set; }

        [StringLength(20)]
        public string DonViTinh { get; set; }

        [Column(TypeName = "decimal(15,2)")]
        [Required]
        public decimal GiaNhap { get; set; }

        [Column(TypeName = "decimal(15,2)")]
        [Required]
        public decimal GiaBan { get; set; }

        public int SoLuongTon { get; set; } = 0;

        [StringLength(50)]
        public string SKU { get; set; }

        [StringLength(100)]
        public string Barcode { get; set; }
       
        [StringLength(255)]
        public string? HinhAnh { get; set; }

        public bool TrangThai { get; set; } = true;

        public DateTime NgayTao { get; set; } = DateTime.Now;
        public DateTime NgayCapNhat { get; set; } = DateTime.Now;

        // Navigation collections
        public virtual ICollection<DanhGia> DanhGias { get; set; } = new List<DanhGia>();
        public virtual ICollection<KhuyenMai> KhuyenMais { get; set; } = new List<KhuyenMai>();
        public virtual ICollection<ChiTietHoaDon> ChiTietHoaDons { get; set; } = new List<ChiTietHoaDon>();
        public virtual ICollection<HinhAnhSanPham> HinhAnhSanPhams { get; set; } = new List<HinhAnhSanPham>();
    }
}
