using System;


namespace WebApplication2.Models
{
    public class PanelGroupViewModel
    {
        public Nullable<int> ID { get; set; }
        public Nullable<int> FormID { get; set; }
        public Nullable<int> UserID { get; set; }
        public Nullable<int> PermissionSegmentID { get; set; }
        public string Label { get; set; }
        public string Glyph { get; set; }
        public string Logo { get; set; }
        public string Description { get; set; }
        public Nullable<int> GroupOrder { get; set; }
        public string CSSGroup { get; set; }
        public Nullable<DateTime> CreateDate { get; set; }

        public Boolean chkSelect { get; set; }
    }
}
