using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class ChartInfoViewModel
    {
        [Display(Name = "ID")]
        public Nullable<int> FormID { get; set; }

        [Display(Name = "TableName")]
        public string TableName { get; set; }

        [Display(Name = "Lable")]
        public string Lable { get; set; }
       
        [Display(Name = "Data")]
        public string Data { get; set; }

        [Display(Name = "Query")]
        public string Query { get; set; }
      


    }
}
