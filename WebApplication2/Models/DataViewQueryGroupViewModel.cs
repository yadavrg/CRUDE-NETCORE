using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class DataViewQueryGroupViewModel
    {
        [Display(Name = "Query Group")]
        public Nullable<int> QueryGroupID { get; set; }
        [Display(Name = "View ID")]
        public Nullable<int> ViewID { get; set; }
        [Required]
        [Display(Name = "Label")]
        public string Label { get; set; }
        [Display(Name = "Glyph")]
        public string Glyph { get; set; }
        [Display(Name = "Description")]
        public string Description { get; set; }
        [Display(Name = "Group Order")]
        public Nullable<int> GroupOrder { get; set; }


        public List<DataViewQueryListViewModel> lst_DataViewQuery { get; set; }

        public Boolean chk_select { get; set; }

    }
}
