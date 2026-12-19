using System;
using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class RoleViewModel
    {

        [Display(Name = "ID")]
        public Nullable<int> RoleID { get; set; }
        [Required]
        [Display(Name = "Title")]
        public string Title { get; set; }
        [Display(Name = "Glyph")]
        public string Glyph { get; set; }
        [Display(Name = "Description")]
        public string Description { get; set; }
        [Display(Name = "Enabled")]
        public Boolean Enabled { get; set; }


        [Display(Name = "Select")]
        public Boolean chk_Select { get; set; }

    }
}
