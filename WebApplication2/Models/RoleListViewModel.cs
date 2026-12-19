using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace WebApplication2.Models
{
    public class RoleListViewModel
    {

        [Display(Name = "iD")]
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

        public List<RoleViewModel> lst_Role { get; set; }
    }
}
