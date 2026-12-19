using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class DataViewActionListViewModel
    {
        [Display(Name = "Action")]
        public Nullable<int> ActionID { get; set; }
        [Display(Name = "View")]
        public Nullable<int> ViewID { get; set; }
        [Display(Name = "Permission Segment")]
        public Nullable<int> PermissionSegmentID { get; set; }
        [Display(Name = "Is Per Row")]
        public Boolean IsPerRow { get; set; }
        [Display(Name = "Parent Action")]
        public Nullable<int> ParentActionID { get; set; }
        [Display(Name = "Action Type")]
        public Nullable<int> ActionType { get; set; }
        public List<SelectListItem> lst_sli_DataViewActionType { get; set; }
        [Display(Name = "Label")]
        [ifOneIsRequired("Glyph", ErrorMessage = "Label and Glyph anyone is required")]
        public string Label { get; set; }
        [Display(Name = "Glyph")]
        public string Glyph { get; set; }
        [Display(Name = "Tool Tip")]
        public string Tooltip { get; set; }
        [Display(Name = "Description")]
        public string Description { get; set; }
        [Display(Name = "CSS Button")]
        public string CSSButton { get; set; }
        [Display(Name = "Action Order")]
        public Nullable<int> ActionOrder { get; set; }
        [Display(Name = "Flags")]
        public Nullable<int> Flags { get; set; }
        [Required]
        [Display(Name = "Action Expression")]
        public string ActionExpression { get; set; }
        [Display(Name = "CSS Btn")]
        public string CSSBtn { get; set; }

        public List<DataViewActionViewModel> lst_DataViewAction { get; set; }

        [Display(Name = "Select")]
        public Boolean chk_Select { get; set; }

    }

}
