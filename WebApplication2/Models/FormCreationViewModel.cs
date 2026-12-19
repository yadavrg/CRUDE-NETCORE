using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class FormCreationViewModel
    {
        [Display(Name = "ID")]
        public Nullable<int> ID { get; set; }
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


        [Display(Name = "dbtable")]
        public string DbTable { get; set; }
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

        [Display(Name = "Table Available")]
        public Boolean CheckAvailability { get; set; }

        [Display(Name = "Table Name")]
        public string TableName { get; set; }
        [Display(Name = "DataSource")]
        public string DataSource { get; set; }


        [Display(Name = "Permission Segment")]
        public Nullable<int> PermissionSegmentID { get; set; }
        public List<SelectListItem> lst_SLI_PermissionSegmentID { get; set; }


        [Display(Name = "Comment Section")]
        public int CommentID{ get; set; }

        [Display(Name = "DB Table Comments")]
        public string dbtablecomments { get; set; }

    }
}
