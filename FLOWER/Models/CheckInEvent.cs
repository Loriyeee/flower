
using System;
using System.ComponentModel.DataAnnotations;

namespace FLOWER.Models
{
    public class CheckInEvent
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "活動主題")]
        public string Title { get; set; }

        [Display(Name = "活動說明")]
        public string Description { get; set; }

        [Required]
        [Display(Name = "打卡密碼")]
        public string Code { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "開始日期")]
        public DateTime? StartDate { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "結束日期")]
        public DateTime? EndDate { get; set; }

        [Display(Name = "是否結案")]
        public bool IsClosed { get; set; }

        [Display(Name = "是否目前活動")]
        public bool IsCurrent { get; set; }

        [Display(Name = "建立時間")]
        public DateTime CreatedAt { get; set; }
    }
}
