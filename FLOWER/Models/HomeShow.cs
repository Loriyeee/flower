using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FLOWER.Models
{
    public class HomeShow
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string ImagePath { get; set; }
        public string LinkUrl { get; set; }
        public string Category { get; set; }
        public int SortOrder { get; set; }
        public bool IsActive { get; set; }
    }
}