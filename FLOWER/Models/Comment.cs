using System;
using System.ComponentModel.DataAnnotations;

namespace FLOWER.Models
{
    public class Comment
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "請輸入您的姓名")]
        [Display(Name = "姓名")]
        public string Name { get; set; }

        [EmailAddress(ErrorMessage = "Email 格式不正確")]
        [Display(Name = "Email")]
        public string Email { get; set; }


        [Required(ErrorMessage = "請選擇分類")]
        [Display(Name = "分類")]
        public string Category { get; set; }

        [Required(ErrorMessage = "請輸入留言內容")]
        [Display(Name = "留言內容")]
        public string Content { get; set; }

        [Range(1, 5)]
        [Display(Name = "評分")]
        public int Rating { get; set; }

        [Display(Name = "留言圖片")]
        public string ImagePath { get; set; }

        [Display(Name = "管理員回覆")]
        public string Reply { get; set; }

        [Display(Name = "回覆時間")]
        [DataType(DataType.DateTime)]
        public DateTime? ReplyTime { get; set; }

        [Display(Name = "留言時間")]
        public DateTime CreateTime { get; set; }
    }
}
