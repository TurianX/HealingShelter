using HealingShelter.Models;
using System.ComponentModel.DataAnnotations;

namespace HealingShelter.Models
{
    public class Register
    {
        [Key]
            [Required(ErrorMessage = "กรุณาป้อนรหัสผู้ใช้งาน")]
            public string CustumerID { get; set; }

            [Required(ErrorMessage = "กรุณาป้อนชื่อผู้ใช้งาน")]
            public string CustumerName { get; set; }

            [Required(ErrorMessage = "กรุณาป้อนนามสกุลผู้ใช้งาน")]
            public string CustumerSuname { get; set; }

            [Required(ErrorMessage = "กรุณาใส่วันเกิดของผู้ใช้งาน")]
            public string BirthDate { get; set; }

            [Required(ErrorMessage = "กรุณาใส่เพศของผู้ใช้งาน")]
            public string Gender { get; set; }

            [Required(ErrorMessage = "กรุณาป้อน Email สำหรับสมัครสมาชิก")]
            public string Email { get; set; }

            [Required(ErrorMessage = "กรุณาป้อนรหัสผ่าน")]
            [StringLength(10, ErrorMessage = "รหัสผ่านไม่เกิน 10 ตัว")]
            public string Password { get; set; }

            [Compare("Password", ErrorMessage = "รหัสผ่านไม่ตรงกัน")]
            [Required(ErrorMessage = "กรุณายืนยันรหัสผ่านอีกครั้ง")]
            public string ConfirmPassword { get; set; }
            public bool AcceptTerms { get; set; }

            public string RememberMe { get; set; }
    }
}


