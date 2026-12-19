using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class FormCommentViewModel
    {

        public Nullable<int>  ID { get; set; }
        public Nullable<int> FormID { get; set; }
        public string Comments { get; set; }
        public Nullable<int> DataID { get; set; }
        public Nullable<int> ParentID { get; set; }
        public Nullable<int> UserID { get; set; }
        public string Username { get; set; }
        public DateTime CreationDate {get;set;}
        public Boolean IsTrash { get; set; }

}
}
