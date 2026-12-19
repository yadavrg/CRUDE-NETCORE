using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace WebApplication2.Models
{
    public class DataViewQueryListViewModel
    {
        [Display(Name = "Query")]
        public Nullable<int> QueryID { get; set; }
        [Display(Name = "Query Group")]
        public Nullable<int> QueryGroupID { get; set; }
        [Display(Name = "View")]
        public Nullable<int> ViewID { get; set; }
        [Required]
        [Display(Name = "Lable")]
        public string Label { get; set; }
        [Display(Name = "Glyph")]
        public string Glyph { get; set; }
        [Display(Name = "Query Order")]
        public Nullable<int> QueryOrder { get; set; }
        [Display(Name = "Query Identifier")]
        public string QueryIdentifier { get; set; }
        [Display(Name = "Database Where")]
        public string DBWhere { get; set; }

        public List<DataViewQueryViewModel> lst_DataViewQuery { get; set; }

        public List<SelectListItem> lst_sli { get; set; }

    }
}
