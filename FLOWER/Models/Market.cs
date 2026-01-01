using System;
using System.ComponentModel.DataAnnotations;

namespace FLOWER.Models
{
    public class Market
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; }

        [Required]
        public string Content { get; set; }

        public string Place { get; set; }

        public string ImagePath { get; set; }

        [DataType(DataType.Date)]
        public string Date { get; set; }

        public bool IsActive { get; set; }

        public string Mark { get; set; }
    }
}
