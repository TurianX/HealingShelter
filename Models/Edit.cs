using System;
using HealingShelter.Models;
using System.ComponentModel.DataAnnotations;

namespace HealingShelter.Models
{
	public class Edit
	{
        [Key]
        [Required(ErrorMessage = "กรุณาป้อนชื่อผู้ใช้งาน")]
        public string CustumerName { get; set; }

        [Required(ErrorMessage = "กรุณาป้อนนามสกุลผู้ใช้งาน")]
        public string CustumerSuname { get; set; }

        [Required(ErrorMessage = "กรุณาป้อน Email สำหรับสมัครสมาชิก")]
        public string Email { get; set; }

        [Required(ErrorMessage = "กรุณาใส่วันเกิดของผู้ใช้งาน")]
        public string BirthDate { get; set; }

        [Required(ErrorMessage = "กรุณาใส่เพศของผู้ใช้งาน")]
        public string Gender { get; set; }

        [Required(ErrorMessage = "กรุณาใส่เบอร์โทรศัพท์ของผู้ใช้งาน")]
        [StringLength(10, ErrorMessage = "เบอร์โทรศัพท์ไม่เกิน 10 ตัว")]
        public string Telephone { get; set; }
    
    }
}

