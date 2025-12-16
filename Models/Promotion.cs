using System.ComponentModel.DataAnnotations;

namespace HealingShelter.Models
{
    // Filter: Only Promotion and Event
    public enum PromotionCategory
    {
        Promotion = 1,
        Event = 2
    }

    public class Promotion
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "กรุณากรอกหัวข้อ")]
        [Display(Name = "หัวข้อ (Title)")]
        public string Title { get; set; }

        [Required(ErrorMessage = "กรุณากรอกรายละเอียด")]
        [Display(Name = "รายละเอียด (Description)")]
        public string Description { get; set; }

        [Required(ErrorMessage = "กรุณาระบุวันที่")]
        [DataType(DataType.Date)]
        [Display(Name = "วันที่ (Date)")]
        public DateTime EventDate { get; set; }

        [Required]
        [Display(Name = "ประเภท (Category)")]
        public PromotionCategory Category { get; set; }

        [Required]
        [Display(Name = "ลิงก์รูปภาพ (Image URL)")]
        public string ImageUrl { get; set; }
        
        // Date formatting helper for Thai display
        public string DateDisplay => EventDate.ToString("dd MMMM yyyy", new System.Globalization.CultureInfo("th-TH"));
    }
}