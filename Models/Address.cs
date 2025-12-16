using System.ComponentModel.DataAnnotations;

namespace HealingShelter.Models
{
    public class Address
    {
        [Key]
        [Required(ErrorMessage = "กรุณาป้อนชื่อ - นามสกุล")]
        public string? FullName { get; set; }

        [Required(ErrorMessage = "กรุณาป้อนที่อยู่")]
        public string? CustomerAddress { get; set; }

        [Required(ErrorMessage = "กรุณาป้อนรหัสไปรษณีย์")]
        public string? Postcode { get; set; }

        [Required(ErrorMessage = "กรุณาป้อนเบอร์โทรศัพท์")]
        [StringLength(10, ErrorMessage = "เบอร์โทรศัพท์ไม่เกิน 10 ตัว")]
        public string? PhoneNumber { get; set; }
    }
}
