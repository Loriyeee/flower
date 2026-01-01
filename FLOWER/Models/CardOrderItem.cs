using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace FLOWER.Models
{
    public class CartOrderItem
    {
        public int Id { get; set; }

        [Display(Name = "訂單編號")]
        public int CartOrderId { get; set; }

        [Display(Name = "商品編號")]
        public int ProductId { get; set; }

        [Display(Name = "商品名稱")]
        [StringLength(100)]
        public string ProductName { get; set; }

        [Display(Name = "商品規格")]
        [StringLength(100)]
        public string ProductSpec { get; set; }

        [Display(Name = "單價")]
        [DataType(DataType.Currency)]
        public decimal Price { get; set; }

        [Display(Name = "數量")]
        public int Quantity { get; set; }

        [ForeignKey("CartOrderId")]
        public virtual CartOrder CartOrder { get; set; }
    }
}