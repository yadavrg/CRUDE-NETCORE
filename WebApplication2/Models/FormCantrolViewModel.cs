using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class FormCantrolViewModel
    {
        [Display(Name = "ID")]
        public Nullable<int> ID { get; set; }
        [Display(Name = "User ID")]
        public Nullable<int> UserID { get; set; }
        [Display(Name = "Publish")]
        public Nullable<int> Publish { get; set; }
        [Display(Name = "Title")]
        public string Title { get; set; }
        [Display(Name = "Icon")]
        public string icon { get; set; }
        [Display(Name = "Entity")]
        public string entity { get; set; }
        [Display(Name = "Entities")]
        public string entities { get; set; }
        [Display(Name = "DB Table")]
        public string dbtable { get; set; }
        [Display(Name = "DB Where")]
        public string dbwhere { get; set; }
        [Display(Name = "DB Where Lock")]
        public string dbwherelock { get; set; }
        [Display(Name = "DB Order")]
        public string dborder { get; set; }
        [Display(Name = "DB Column Lead")]
        public string dbcolumnlead { get; set; }
        [Display(Name = "DB Column PK")]
        public string dbcolumnpk { get; set; }
        [Display(Name = "DB Column Icon")]
        public string dbcolumnicon { get; set; }
        [Display(Name = "DB Table Comments")]
        public string dbtablecomments { get; set; }
        [Display(Name = "DataBase Table Users")]
        public string dbtableusers { get; set; }
        [Display(Name = "Script")]
        public string script { get; set; }
        [Display(Name = "Description")]
        public string Description { get; set; }
        [Display(Name = "SP Paging")]
        public string sppaging { get; set; }
        [Display(Name = "SP Login")]
        public string splogin { get; set; }
        [Display(Name = "SP Get")]
        public string spget { get; set; }
        [Display(Name = "SP Delete")]
        public string spdelete { get; set; }
        [Display(Name = "UseTabs")]
        public Boolean useTabs { get; set; }
        [Display(Name = "Database Details")]
        public Boolean dbDetails { get; set; }
        [Display(Name = "XML File")]
        public string xmlfile { get; set; }
        [Display(Name = "URL")]
        public string url { get; set; }
        [Display(Name = "Help")]
        public string help { get; set; }
        [Display(Name = "Data Source Id")]
        public Nullable<int> DataSourceId { get; set; }

        [Display(Name = "Comments ID")]
        public Nullable<int> CommentsID { get; set; }
        [Display(Name = "Creation Date")]
        public Nullable<DateTime> CreationDate { get; set; }
        [Display(Name = "Modif Date")]
        public Nullable<DateTime> wmodifdate { get; set; }
        [Display(Name = "Publish date")]
        public Nullable<DateTime> wpublishdate { get; set; }

        public List<PanelGroupListViewModel> lst_PanelGroup { get; set; }

        public List<FormPanelViewModel> lst_FormPanel { get; set; }

        [Display(Name = "Data row id")]
        public Nullable<int> data_row_id { get; set; }

        public List<FormFieldViewModel> lst_FormField { get; set; }


        public List<DataViewQueryGroupViewModel> lst_DataViewQueryGroup { get; set; }

        public DataViewQueryViewModel obj_DataViewQuery { get; set; }



        [Display(Name = "Flags")]
        public Nullable<int> Flags { get; set; }
        [Display(Name = "Permission Segment")]
        public Nullable<int> PermissionSegmentID { get; set; }

    }

}
