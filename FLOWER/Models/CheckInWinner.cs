
using System;
using System.ComponentModel.DataAnnotations;

namespace FLOWER.Models
{
    public class CheckInWinner
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int MemberId { get; set; }

        [Required]
        public int EventId { get; set; }

        [Display(Name = "獎品")]
        public string Prize { get; set; }

        [Display(Name = "點數")]
        public int? Point { get; set; }

        [Display(Name = "公告時間")]
        public DateTime CreatedAt { get; set; }
    }
}
