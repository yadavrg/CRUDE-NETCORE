using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class UserRoleListViewModel
    {
        [Display(Name = "ID")]
        public Nullable<int> UserRoleID { get; set; }
        [Display(Name = "User ID")]
        public Nullable<int> UserID { get; set; }
        [Display(Name = "Role ID")]
        public Nullable<int> RoleID { get; set; }

        public List<UserRoleViewModel> lst_UserRole { get; set; }
    }
}
