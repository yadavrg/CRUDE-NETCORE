using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Data;


namespace WebApplication2.Models
{
    public class FormFieldViewModel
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
        public string dbtablelov { get; set; }
        public string dborderlov { get; set; }
        public string dbcolumnreadlov { get; set; }
        public string dbcolumndetails { get; set; }
        public string dbwherelov { get; set; }
        public Nullable<Int16> lovmany { get; set; }
        public string lovsplist { get; set; }
        public string img { get; set; }
        public string imglist { get; set; }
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
        public string help { get; set; }
        public string options { get; set; }
        public Nullable<int> Flags { get; set; }
        public List<int> lst_Flags { get; set; }


        public string lovvaluefield { get; set; }
        public string lovgroupfield { get; set; }

        public Nullable<DateTime> CreationDate { get; set; }
        //extra fields
        public string cssclassreq { get; set; }
        public string Fieldtypename { get; set; }
        public Boolean Istrash { get; set; }

        public FormFieldTypeViewModel obj_FormFieldType { get; set; }

        public DataTable dt { get; set; }

        public IEnumerable<SelectListItem> sli_lst { get; set; }

        public IFormFile File { get; set; }

        public Boolean boolvalue { get; set; }

        public string widthClass { get; set; }


        public Nullable<int> dbOrder { get; set; }
        public string dbTooltips { get; set; }
        public string lovUrl { get; set; }
        public string lovStyle { get; set; }
        public string lovglphyfield { get; set; }
        public string lovtooltip { get; set; }
        public string lovaddition { get; set; }
        public string formatpattern { get; set; }
    }
}
