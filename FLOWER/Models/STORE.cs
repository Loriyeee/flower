using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace FLOWER.Models
{
    public class STORE
    {
        [Key]
        public int ID { get; set; }

        [Display(Name = "商品名稱")]
        [StringLength(30)]
        public string NAME { get; set; }

        [Display(Name = "商品規格")]
        [StringLength(30)]
        public string SNAME { get; set; }

        [Display(Name = "圖片檔名")]
        [StringLength(100)]
        public string PICNAME { get; set; }

        [Display(Name = "售價")]
        public int PRICE { get; set; }

        [Display(Name = "備註")]
        [StringLength(100)]
        public string MARK { get; set; }

        [Display(Name = "備註 2")]
        [StringLength(100)]
        public string MARK2 { get; set; }

        [Display(Name = "備註 3")]
        [StringLength(100)]
        public string MARK3 { get; set; }

        [Display(Name = "累積訂購量")]
        public int QTY { get; set; }

        [Display(Name = "成本")]
        public int COST { get; set; }

        [Display(Name = "是否上架")]
        public bool IsAvailable { get; set; }
                
        [Display(Name = "建立時間")]
        public DateTime CreatedAt { get; set; }
    }
}
