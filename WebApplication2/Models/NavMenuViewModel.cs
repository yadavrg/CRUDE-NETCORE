using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class NavMenuViewModel
    {
        public Nullable<int> MenuId { get; set; }
        public Nullable<int> PermissionSegmentId { get; set; }
        public string MenuName { get; set; }
        public string Title { get; set; }
        public string Glyph { get; set; }
        public Nullable<int> MenuLocation { get; set; }
        public Nullable<int> MenuOrder { get; set; }

        public Nullable<DateTime> CreateDate { get; set; }
        public Boolean IsTrash { get; set; }

    }
}
