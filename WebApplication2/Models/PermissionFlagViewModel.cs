using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class PermissionFlagViewModel
    {

        public int Id { get; set; }
        public int KeyValue { get; set; }
        public string Name { get; set; }
        public DateTime CreateDate { get; set; }

    }
}
