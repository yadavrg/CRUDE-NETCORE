using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;

namespace WebApplication2.Models
{
    public class AppViewModel
    {
        [Display(Name = "App ID")]
        public Nullable<long> AppID { get; set; }
        [Required]
        [Display(Name = "App Title")]
        public string AppTitle { get; set; }
        [Required]
        [Display(Name = "Object Name")]
        public string ObjectName { get; set; }
        [Required]
        [Display(Name = "Name Plural")]
        public string NamePlural { get; set; }
        [Required]
        [Display(Name = "Description")]
        public string Description { get; set; }
        [Display(Name = "Created Date")]
        public Nullable<DateTime> CreatedDate { get; set; }
        [Display(Name = "Created By")]
        public Nullable<long> CreatedBy { get; set; }
        [Display(Name = "Updated Date")]
        public Nullable<DateTime> UpdatedDate { get; set; }
        [Display(Name = "Updated By")]
        public Nullable<long> UpdatedBy { get; set; }
        [Display(Name = "Is Deleted")]
        public Boolean IsDeleted { get; set; }

        [Display(Name = "App Primary Key")]
        public string AppPrimaryKey { get; set; }

        public List<FormCantrolViewModel> lst_FormCantrol { get; set; }
        public List<FormCantrolViewModel> lst_Form_SideBar { get; set; }
        public List<DataTable> lst_dt_view { get; set; }

        public DataTable dt_view { get; set; }
        public DataSet ds_view { get; set; }

        public Nullable<int> Defult_form_id { get; set; }

        public Nullable<int> FormId { get; set; }

        public string DEfult_ColumnName { get; set; }

        public string Defult_TableName { get; set; }

        public string Select_Export_Type { get; set; }

        public List<SelectListItem> lst_sli { get; set; }
        public List<DataViewActionViewModel> lst_DataViewAction { get; set; }
        public List<FormCommentViewModel> lst_Cmnt { get; set; }
        public List<FormCommentViewModel> lst_SubCmnt { get; set; }

        public List<EmailSettingsViewModel> lst_Email { get; set; }
    }
}
