using System;

namespace WebApplication2.Models
{
    public class EnumViewModel
    {
        public Nullable<int> id { get; set; }
        public Nullable<int> keyId { get; set; }
        public string Name { get; set; }
        public Nullable<DateTime> CreateDate { get; set; }

        public Boolean chk_Select { get; set; }
    }
}
