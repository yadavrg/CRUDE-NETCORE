using System;
using System.Collections.Generic;

namespace WebApplication2.Models
{
    public class DataViewActionParameterViewModel
    {
        public Nullable<int> ActionParameterID { get; set; }
        public Nullable<int> ActionID { get; set; }
        public Nullable<int> ViewID { get; set; }
        public string ParamName { get; set; }
        public string Label { get; set; }
        public string Glyph { get; set; }
        public string Help { get; set; }
        public string Tooltip { get; set; }
        public string Placeholder { get; set; }
        public Nullable<int> ParamOrder { get; set; }
        public Nullable<int> ParamType { get; set; }
        public string DefaultValue { get; set; }
        public string Format { get; set; }
        public Nullable<int> MaxLength { get; set; }
        public Nullable<int> Height { get; set; }
        public Nullable<int> Width { get; set; }
        public Nullable<int> Flags { get; set; }
        public string CSSLabel { get; set; }
        public Nullable<int> LOVViewId { get; set; }
        public Nullable<int> LOVType { get; set; }
        public Boolean LOVIsMultiple { get; set; }


        public Boolean chk_Select { get; set; }

    }
}
