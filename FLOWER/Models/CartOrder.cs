using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace FLOWER.Models
{
    public class CartOrder
    {
        public int Id { get; set; }

        [Display(Name = "會員編號")]
        public int MemberId { get; set; }

        [Display(Name = "訂單日期")]
        [DataType(DataType.DateTime)]
        public DateTime OrderDate { get; set; }

        [Display(Name = "使用點數")]
        public int UsedPoints { get; set; }

        [Display(Name = "總金額")]
        [DataType(DataType.Currency)]
        public decimal TotalAmount { get; set; }

        [Display(Name = "匯款資訊")]
        [StringLength(300)]
        public string Remark { get; set; }

        [Display(Name = "訂單狀態")]
        [Required]
        [StringLength(50)]
        public string OrderStatus { get; set; }  // 例如：待付款、已付款、已出貨

        // 關聯屬性
        public virtual Member Member { get; set; }

        [Display(Name = "訂單明細")]
        public virtual ICollection<CartOrderItem> Items { get; set; }
    }
}