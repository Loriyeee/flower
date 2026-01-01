using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FLOWER.Models
{
    public class ORDER
    {
        public int ID { get; set; }
        public string NAME { get; set; }
        public string TEL { get; set; }
        public string LINE { get; set; }
        public string MAIL { get; set; }
        public DateTime? DEMAND_DATE { get; set; }
        public string TIME { get; set; }

        public string ITEM1 { get; set; }
        public string ITEM2 { get; set; }
        public string ITEM3 { get; set; }
        public string ITEM4 { get; set; }
        public string ITEM5 { get; set; }

        public string KIND { get; set; }
        public int QTY { get; set; }
        public int PRICE { get; set; }
        public string MEMO { get; set; }

        public string CUSTOM_ITEMS { get; set; }

        public string CloseCode { get; set; }  // "Y" 表示已結案，其餘表示未結案

    }
}