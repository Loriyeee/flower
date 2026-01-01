using System;

namespace FLOWER.ViewModels
{
    public class CheckInEventViewModel
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public string Description { get; set; } // ✅ 加上這行

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public string Code { get; set; }

        public bool IsCurrent { get; set; }

        public bool IsClosed { get; set; }

        public int CheckInCount { get; set; }  // 打卡人數
    }
}
