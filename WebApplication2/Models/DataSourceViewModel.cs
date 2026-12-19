using System;

namespace WebApplication2.Models
{
    public class DataSourceViewModel
    {
        public Nullable<int> DataSourceId { get; set; }
        public string Label { get; set; }
        public string ConnStringName { get; set; }
        public string SourceType { get; set; }
    }
}
