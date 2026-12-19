using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApplication2.Models
{
    public class DataViewQueryViewModel
    {
        public Nullable<int> QueryID { get; set; }
        public Nullable<int> QueryGroupID { get; set; }
        public Nullable<int> ViewID { get; set; }
        public string Label { get; set; }
        public string Glyph { get; set; }
        public Nullable<int> QueryOrder { get; set; }
        public string QueryIdentifier { get; set; }
        public string DBWhere { get; set; }


        public Boolean chk_select { get; set; }

        public List<SelectListItem> lst_sli { get; set; }

    }
}
