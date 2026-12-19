using System;
using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class PermissionSegmentViewModel
    {

        [Display(Name = "ID")]
        public Nullable<int> PermissionSegmentID { get; set; }
        [Display(Name = "Title")]
        public string Title { get; set; }
        [Display(Name = "Description")]
        public string Description { get; set; }
        [Display(Name = "Enabled")]
        public Boolean Enabled { get; set; }

    }
}
