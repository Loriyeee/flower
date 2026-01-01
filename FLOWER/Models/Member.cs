using System;
using System.ComponentModel.DataAnnotations;

namespace FLOWER.Models
{
    public class Member
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "請輸入帳號")]
        [StringLength(50)]
        [Display(Name = "帳號")]
        public string Account { get; set; }

        [Required(ErrorMessage = "請輸入密碼")]
        [StringLength(50)]
        [DataType(DataType.Password)]
        [Display(Name = "密碼")]
        public string Password { get; set; }

        [StringLength(100)]
        [Display(Name = "姓名")]
        public string Name { get; set; }

        [StringLength(100)]
        [DataType(DataType.EmailAddress)]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [StringLength(200)]
        [Display(Name = "聯絡地址")]
        public string Address { get; set; }

        [StringLength(50)]
        [Display(Name = "LINE ID")]
        public string LineID { get; set; }

        [Display(Name = "目前點數")]
        public int Points { get; set; }

        [Display(Name = "點數到期日")]
        [DataType(DataType.Date)]
        public DateTime? PointsExpiryDate { get; set; }

        [Required]
        [StringLength(20)]
        [Display(Name = "會員角色")]
        public string Role { get; set; } // "Admin" 或 "User"
    }
}
