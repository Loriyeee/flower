
using System;
using System.ComponentModel.DataAnnotations;

namespace FLOWER.Models
{
    public class CheckInRecord
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int MemberId { get; set; }

        [Required]
        public int EventId { get; set; }

        [Display(Name = "打卡時間")]
        public DateTime CheckInTime { get; set; }

        public virtual CheckInEvent CheckInEvent { get; set; }

    }
}
