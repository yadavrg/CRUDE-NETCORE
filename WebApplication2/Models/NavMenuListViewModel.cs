using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class NavMenuListViewModel
    {
        public Nullable<int> MenuId { get; set; }
        public Nullable<int> PermissionSegmentId { get; set; }
        [Display(Name = "Menu Name")]
        [Required]
        public string MenuName { get; set;}
       
        public string Title { get; set; }

        public string Glyph { get; set; }
        [Display(Name = "Menu Location")]
        public Nullable<int> MenuLocation{ get; set; }


        public Boolean Flag { get; set; }

        [Display(Name = "Menu Order")]
        public Nullable<int> MenuOrder { get; set; }

        public Nullable<DateTime> CreateDate { get; set; }
        public Boolean IsTrash { get; set; }

        public IList<NavMenuViewModel> lstMenu { get; set; }

    }
}
