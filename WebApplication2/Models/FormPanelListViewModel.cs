using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace WebApplication2.Models
{
    public class FormPanelListViewModel
    {

        public Nullable<int> ID { get; set; }
        public Nullable<int> FormID { get; set; }
        public Nullable<int> UserID { get; set; }
        public Nullable<int> TypeID { get; set; }
        public Nullable<int> ModeID { get; set; }
        public Nullable<int> TabID { get; set; }
        public string Label { get; set; }
        public string Width { get; set; }
        public string CSSClass { get; set; }
        public string CSSClassLabel { get; set; }
        public Nullable<Int16> Readonly { get; set; }
        public Boolean Optional { get; set; }
        public Nullable<Int16> pPos { get; set; }
        public string DBtableDetails { get; set; }
        public string DBcolumnDetails { get; set; }
        public string DBWhere { get; set; }
        public string DBOrder { get; set; }
        public string Pix { get; set; }
        public string Pix2 { get; set; }
        public string help { get; set; }
        public string Summary { get; set; }
        public Nullable<DateTime> CreationDate { get; set; }


        public string PanelClass { get; set; }

        public Nullable<int> PanelCount { get; set; }

        public Boolean chkSelect { get; set; }

        public List<FormPanelListViewModel> lst_FormPanel { get; set; }

        [Display(Name = "Permission Segment")]
        public Nullable<int> PermissionSegmentID { get; set; }
    }
}
