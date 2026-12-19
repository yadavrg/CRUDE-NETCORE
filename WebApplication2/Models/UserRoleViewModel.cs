using System;
using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class UserRoleViewModel
    {
        [Display(Name = "ID")]
        public Nullable<int> UserRoleID { get; set; }
        [Display(Name = "User ID")]
        public Nullable<int> UserID { get; set; }
        [Display(Name = "Role ID")]
        public Nullable<int> RoleID { get; set; }

    }
}
