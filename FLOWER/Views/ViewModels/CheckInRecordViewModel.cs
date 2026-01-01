using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FLOWER.Models.ViewModels
{
    public class CheckInRecordViewModel
    {
        public string EventTitle { get; set; }       // 來自 CheckInEvent.Title
        public DateTime CheckInTime { get; set; }    // 來自 CheckInRecord.CheckInTime
    }


}