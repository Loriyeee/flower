using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace FLOWER.Models
{
    public class Work
    {
        [Key]
        public int Id { get; set; }

        // 🔹 作品/留言標題
        [Required(ErrorMessage = "請輸入標題")]
        [StringLength(100)]
        public string Title { get; set; }

        // 🔹 分類（例如：花藝、手作、卡片）
        [StringLength(50)]
        public string Category { get; set; }

        // 🔹 內容（作品說明 / 留言內容）
        [Required(ErrorMessage = "請輸入內容")]
        public string Content { get; set; }

        // 🔹 評分（排序用，可選）
        [Range(1, 5)]
        public int Rating { get; set; }

        // 🔹 圖片路徑
        public string ImagePath { get; set; }

        // 🔹 建立時間
        public DateTime CreateTime { get; set; }

        // 🔹 分享者名稱
        [StringLength(50)]
        public string Author { get; set; }
    }
}