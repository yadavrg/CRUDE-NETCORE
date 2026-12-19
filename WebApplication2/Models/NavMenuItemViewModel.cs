using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class NavMenuItemViewModel
    {
        public Nullable<int> NavID { get; set; }
        public Nullable<int> MenuID { get; set; }
        public Nullable<int> ParentNavId { get; set; }
        public string Label { get; set; }
        public Nullable<int> NavOrder { get; set; }
        public string Glyph { get; set; }
        public string Tooltip { get; set; }
        public string NavUri { get; set; }
        public Nullable<int> ViewID { get; set; }
        public Nullable<int> PageID { get; set; }
        public Boolean OpenUriInIFRAME { get; set; }
        public Nullable<DateTime> CreateDate { get; set; }
        public Boolean IsTrash { get; set; }

        public string MenuName { get; set; }
    }
}
