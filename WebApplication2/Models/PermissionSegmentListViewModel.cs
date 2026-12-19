using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class PermissionSegmentListViewModel
    {

        [Display(Name = "ID")]
        public Nullable<int> PermissionSegmentID { get; set; }
        [Required]
        [Display(Name = "Title")]
        public string Title { get; set; }
        [Display(Name = "Description")]
        public string Description { get; set; }
        [Display(Name = "Enabled")]
        public Boolean Enabled { get; set; }

        public List<PermissionSegmentViewModel> lst_PermissionSegment { get; set; }
    }
}
