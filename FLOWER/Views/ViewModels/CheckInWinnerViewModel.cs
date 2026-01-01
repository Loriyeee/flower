using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


namespace FLOWER.Models.ViewModels
{
    public class CheckInWinnerViewModel
    {
        public string EventTitle { get; set; }
        public string MemberAccount { get; set; }
        public string MemberName { get; set; }
        public string Prize { get; set; }
        public int? Point { get; set; }
        public System.DateTime CreatedAt { get; set; }
    }
}
