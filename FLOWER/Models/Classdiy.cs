

using System;
using System.ComponentModel.DataAnnotations;

namespace FLOWER.Models
{
    public class Classdiy
    {
        [Key]
        public int ID { get; set; } // 系統自動編號

        public int StoreID { get; set; } // 店家編號

        [Required]
        [Display(Name = "課程名稱")]
        public string ClassName { get; set; }

        // 加上這一行，解決 image_0cf6cd.png 的報錯
        [Display(Name = "課程類別")]
        public string Category { get; set; }

        [Required]
        [Display(Name = "費用(點數)")]
        public int PointCost { get; set; }

        [Required]
        [Display(Name = "上課日期")]
        public DateTime ClassDate { get; set; }

        [Required]
        [Display(Name = "人數上限")]
        public int LimitNum { get; set; }

        [Display(Name = "課程說明")]
        public string Description { get; set; }

        public string Status { get; set; }
    }
}