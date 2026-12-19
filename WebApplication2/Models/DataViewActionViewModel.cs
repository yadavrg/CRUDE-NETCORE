using System;
using System.Collections.Generic;

namespace WebApplication2.Models
{
    public class DataViewActionViewModel
    {
        public Nullable<int> ActionID { get; set; }
        public Nullable<int> ViewID { get; set; }
        public Nullable<int> PermissionSegmentID { get; set; }
        public Boolean IsPerRow { get; set; }
        public Nullable<int> ParentActionID { get; set; }
        public Nullable<int> ActionType { get; set; }
        public string Label { get; set; }
        public string Glyph { get; set; }
        public string Tooltip { get; set; }
        public string Description { get; set; }
        public string CSSButton { get; set; }
        public Nullable<int> ActionOrder { get; set; }
        public Nullable<int> Flags { get; set; }
        public string ActionExpression { get; set; }
        public string CSSBtn { get; set; }

        public Boolean chk_Select { get; set; }
        public List<DataViewActionParameterViewModel> lst_DataViewActionParameter { get; set; }
    }
}
