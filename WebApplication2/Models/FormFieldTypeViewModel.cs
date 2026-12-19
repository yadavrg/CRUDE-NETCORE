using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebApplication2.Models
{
    public class FormFieldTypeViewModel
    {
        public Nullable<int> ID { get; set; }
        public Nullable<int> ftPos { get; set; }
        public string name { get; set; }
        public string typePix { get; set; }
        public string xmlname { get; set; }
        public string sqlname { get; set; }
        public string description { get; set; }
        public Nullable<int> publish { get; set; }


    }
}
