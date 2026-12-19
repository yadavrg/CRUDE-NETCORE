using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;



namespace WebApplication2.Models
{
    public class DataViewActionParameterListViewModel
    {
        [Display(Name = "Action Parameter")]
        public Nullable<int> ActionParameterID { get; set; }
        [Display(Name = "Action")]
        public Nullable<int> ActionID { get; set; }
        public List<SelectListItem> lst_sli_ActionID { get; set; }
        [Required]
        [Display(Name = "View ID")]
        public Nullable<int> ViewID { get; set; }
        [Required]
        [Display(Name = "Param Name")]
        public string ParamName { get; set; }
        [ifOneIsRequired("Glyph", ErrorMessage = "Label and Glyph anyone is required")]
        [Display(Name = "Label")]
        public string Label { get; set; }
        [Display(Name = "Glyph")]
        public string Glyph { get; set; }
        [Display(Name = "Help")]
        public string Help { get; set; }
        [Display(Name = "Tool Tip")]
        public string Tooltip { get; set; }
        [Display(Name = "Place Holder")]
        public string Placeholder { get; set; }
        [Display(Name = "Param Order")]
        public Nullable<int> ParamOrder { get; set; }
        [Display(Name = "Param Type")]
        public Nullable<int> ParamType { get; set; }
        public List<SelectListItem> lst_sli_DataViewActionParamType { get; set; }
        [Display(Name = "Default Value")]
        public string DefaultValue { get; set; }
        [Display(Name = "Format")]
        public string Format { get; set; }
        [Display(Name = "Max Length")]
        public Nullable<int> MaxLength { get; set; }
        [Display(Name = "Height")]
        public Nullable<int> Height { get; set; }
        [Display(Name = "Width")]
        public Nullable<int> Width { get; set; }
        [Display(Name = "Flags")]
        public Nullable<int> Flags { get; set; }
        [Display(Name = "CSS Label")]
        public string CSSLabel { get; set; }
        [Display(Name = "LOV View Id")]
        public Nullable<int> LOVViewId { get; set; }
        [Display(Name = "LOV Type")]
        public Nullable<int> LOVType { get; set; }
        public List<SelectListItem> lst_sli_DataViewActionParamLOVType { get; set; }
        [Display(Name = "LOV Is Multiple")]
        public Boolean LOVIsMultiple { get; set; }

        public List<DataViewActionParameterViewModel> lst_DataViewActionParameter { get; set; }

        [Display(Name = "Select")]
        public Boolean chk_Select { get; set; }

    }
}
