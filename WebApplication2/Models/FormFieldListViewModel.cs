using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace WebApplication2.Models
{
    public class FormFieldListViewModel
    {
        public Nullable<int> ID { get; set; }
        public Nullable<int> FormID { get; set; }
        public Nullable<int> UserID { get; set; }
        public Nullable<int> Publish { get; set; }
        public Nullable<int> PanelID { get; set; }
        public Nullable<Int16> PanelIndex { get; set; }
        public string Label { get; set; }
        public string LabelEdit { get; set; }
        public string LabelList { get; set; }
        public Nullable<int> TypeID { get; set; }
        public List<SelectListItem> lst_type { get; set; }
        public string dbcolumn { get; set; }
        public string dbcolumnread { get; set; }
        public string dbcolumnicon { get; set; }
        public string jsvalidation { get; set; }
        public string jsdependency { get; set; }
        public string dependency { get; set; }
        public Nullable<int> min { get; set; }
        public Nullable<int> max { get; set; }
        public Nullable<Int16> maxlength { get; set; }
        public string regexp { get; set; }
        [Display(Name = "Linked Table (dbtablelov)")]
        public string dbtablelov { get; set; }
        [Display(Name = "Linked Table order (dborderlov)")]
        public string dborderlov { get; set; }
        [Display(Name = "Linked Table Title Field (dbcolumnreadlov)")]
        public string dbcolumnreadlov { get; set; }
        public string dbcolumndetails { get; set; }
        public string dbwherelov { get; set; }
        public Nullable<Int16> lovmany { get; set; }
        public string lovsplist { get; set; }
        public string img { get; set; }
        public string imglist { get; set; }
        [Display(Name = "Default Value")]
        public string defaultvalue { get; set; }
        public Nullable<Int16> Readonly { get; set; }
        public Boolean required { get; set; }
        public Boolean optional { get; set; }
        public string format { get; set; }
        public Nullable<Int16> fpos { get; set; }
        public string link { get; set; }
        public string linklabel { get; set; }
        public string linktarget { get; set; }
        public Boolean search { get; set; }
        public Boolean searchadv { get; set; }
        public Boolean searchlist { get; set; }
        public Boolean lookup { get; set; }
        public string cssclass { get; set; }
        public string cssclassview { get; set; }
        public string cssclasslabel { get; set; }
        public Nullable<Int16> height { get; set; }
        public Nullable<Int16> width { get; set; }
        [Display(Name = "Description")]
        public string help { get; set; }
        public string options { get; set; }
        public Nullable<DateTime> CreationDate { get; set; }
        public Nullable<int> Flags { get; set; }

        

        [Display(Name = "Linked Table Value Field (lovvaluefield)")]
        public string lovvaluefield { get; set; }
        [Display(Name = "Linked Table group Field (lovvaluefield)")]
        public string lovgroupfield { get; set; }
        //extra fields
        public Boolean Flag1 { get; set; }
        public Boolean Flag2 { get; set; }
        public Boolean Flag3 { get; set; }
        public Boolean Flag4 { get; set; }
        public Boolean Flag5 { get; set; }
        public Boolean Flag6 { get; set; }
        public Boolean Flag7 { get; set; }
        public Boolean Flag8 { get; set; }
        public Boolean Flag9 { get; set; }

        public Nullable<int> dbOrder { get; set; }
        public string dbTooltips { get; set; }
        public string lovUrl { get; set; }
        public string lovStyle { get; set; }
        public string lovglphyfield { get; set; }
        public string lovtooltip { get; set; }
        public string lovaddition { get; set; }
        public string formatpattern { get; set; }



        public IEnumerable<SelectListItem> sli_lst { get; set; }


        public List<FormFieldViewModel> lstFormField { get; set; }

        public List<FormPanelViewModel> lstFormPanel { get; set; }

    }
}
