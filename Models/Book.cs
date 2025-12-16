using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealingShelter.Models
{
    public class Book
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "กรุณากรอกชื่อหนังสือ")]
        [Display(Name = "ชื่อหนังสือ")]
        public string Title { get; set; }

        [Required(ErrorMessage = "กรุณากรอกชื่อผู้เขียน")]
        [Display(Name = "ผู้เขียน")]
        public string Author { get; set; }

        [Required(ErrorMessage = "กรุณากรอกสำนักพิมพ์")]
        [Display(Name = "สำนักพิมพ์")]
        public string Publisher { get; set; }

        [Required(ErrorMessage = "กรุณาระบุหมวดหมู่")]
        [Display(Name = "หมวดหมู่")]
        public string Category { get; set; }

        [Required(ErrorMessage = "กรุณากรอกเรื่องย่อ")]
        [Display(Name = "เรื่องย่อ")]
        public string Description { get; set; }

        [Required]
        [Display(Name = "ราคาเต็ม (บาท)")]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal OriginalPrice { get; set; }

        [Required]
        [Display(Name = "ราคาขาย (บาท)")]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal SalePrice { get; set; }

        [Required]
        [Display(Name = "ลิงก์รูปภาพปก")]
        public string CoverImageUrl { get; set; }

        // Helper to calculate savings
        public decimal SaveAmount => OriginalPrice - SalePrice;
        public decimal SavePercent => OriginalPrice > 0 ? ((OriginalPrice - SalePrice) / OriginalPrice) * 100 : 0;
    }
}