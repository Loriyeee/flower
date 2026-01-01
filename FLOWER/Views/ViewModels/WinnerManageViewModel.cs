using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FLOWER.Models.ViewModels
{
    public class WinnerManageViewModel
    {
        public int Id { get; set; }
        public string EventTitle { get; set; }
        public int EventId { get; set; }
        public string MemberAccount { get; set; }
        public string MemberName { get; set; }
        public string Prize { get; set; }
        public int? Point { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
