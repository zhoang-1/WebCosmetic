using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;


namespace Web_Cosmetic.Models.Entities
{
    [Table("KHUYENMAI")]
    public class KhuyenMai
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaKhuyenMai { get; set; }

        [Required]
        [StringLength(200)]
        public string TenKhuyenMai { get; set; }

        //Khóa Ngoại
        [Required]
        public int MaSanPham { get; set; }

        [ValidateNever]
        [JsonIgnore]
        public virtual SanPham SanPham { get; set; }

        //Kiểu enum (Chọn 1)
        [Required]
        [Column(TypeName = "varchar(20)")]
        public string LoaiKhuyenMai { get; set; } // 'PHANTRAM', 'TIENMAT', 'SANPHAM'

        [Column(TypeName = "decimal(10,2)")]
        public decimal? GiaTri { get; set; }

        [Required]
        public DateTime NgayBatDau { get; set; }

        [Required]
        public DateTime NgayKetThuc { get; set; }
        public int? SoLuong { get; set; }
        public bool TrangThai { get; set; } = true;
        public DateTime NgayTao { get; set; } = DateTime.Now;
    }
}
