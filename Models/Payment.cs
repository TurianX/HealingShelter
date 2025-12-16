using Microsoft.AspNetCore.Http;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealingShelter.Models
{
    public class Payment
    {
        [Key]

        [DisplayName("ธนาคาร")]
        [Required(ErrorMessage = "Please enter the payment type.")]
        public string PaymentType { get; set; }

        [DisplayName("ชื่อ-นามสกุล")]
        [Required(ErrorMessage = "Please enter the holder's name.")]
        public string HolderName { get; set; }

        [DisplayName("เลขท้าย 4 ตัว")]
        [Required(ErrorMessage = "Please enter the last 4 digits of the payment number.")]
        public string PaymentNumber { get; set; }

        [DisplayName("เบอร์โทรศัพท์")]
        [Required(ErrorMessage = "Please enter the phone number.")]
        public string PhoneNumber { get; set; }
    }
}