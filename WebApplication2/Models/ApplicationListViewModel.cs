using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class ApplicationListViewModel
    {
        [Display(Name = "App ID")]
        public Nullable<long> AppID { get; set; }
        [Required]
        [Display(Name = "App Title")]
        public string AppTitle { get; set; }
        [Required]
        [Display(Name = "Object Name")]
        public string ObjectName { get; set; }

        [Display(Name = "Name Plural")]
        public string NamePlural { get; set; }

        [Display(Name = "Description")]
        public string Description { get; set; }
        [Display(Name = "Created Date")]
        public Nullable<DateTime> CreatedDate { get; set; }
        [Display(Name = "Created By")]
        public Nullable<long> CreatedBy { get; set; }
        [Display(Name = "Updated Date")]
        public Nullable<DateTime> UpdatedDate { get; set; }
        [Display(Name = "Updated By")]
        public Nullable<long> UpdatedBy { get; set; }
        [Display(Name = "Is Deleted")]
        public Boolean IsDeleted { get; set; }

        public List<ApplicationViewModel> lstApp { get; set; }


    }
}
