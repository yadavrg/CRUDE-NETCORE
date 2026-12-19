using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class UserListViewModel
    {
        [Display(Name = "ID")]
        public Nullable<int> ID { get; set; }
        [Display(Name = "User ID")]
        public object UserID { get; set; }
        [Display(Name = "Publish")]
        public Nullable<int> Publish { get; set; }
        [Display(Name = "Admin")]
        public Nullable<int> Admin { get; set; }
        [Display(Name = "intro")]
        public string intro { get; set; }
        [Display(Name = "Login")]
        public string Login { get; set; }
        [Display(Name = "Password")]
        public string Password { get; set; }

        [Display(Name = "Tag Line")]
        public string TagLine { get; set; }
        [Display(Name = "First Name")]
        public string Firstname { get; set; }
        [Display(Name = "Last Name")]
        public string Lastname { get; set; }
        [Display(Name = "URL")]
        public string URL { get; set; }
        [Required]
        [Display(Name = "Email")]
        public string email { get; set; }
        [Display(Name = "Phone")]
        public string phone { get; set; }
        [Display(Name = "Cell")]
        public string cell { get; set; }
        [Display(Name = "Fax")]
        public string fax { get; set; }
        [Display(Name = "Address")]
        public string Address { get; set; }
        [Display(Name = "City")]
        public string City { get; set; }
        [Display(Name = "State")]
        public string State { get; set; }
        [Display(Name = "Zip")]
        public string Zip { get; set; }
        [Display(Name = "Country")]
        public string Country { get; set; }
        [Display(Name = "Notes")]
        public string Notes { get; set; }
        [Display(Name = "Last Visit")]
        public Nullable<DateTime> lastvisit { get; set; }
        [Display(Name = "nbVisits")]
        public Nullable<int> nbVisits { get; set; }
        [Display(Name = "Comment Count")]
        public Nullable<int> CommentCount { get; set; }
        [Display(Name = "Creation Date")]
        public Nullable<DateTime> creationdate { get; set; }

        public Boolean IsEnable { get; set; }
        public Boolean IsActive { get; set; }

        public List<UserViewModel> lst_user { get; set; }
        public List<RoleViewModel> lst_role { get; set; }
        public List<UserViewModel> lst_all_user { get; set; }
        public List<UserRoleViewModel> lst_UserRole { get; set; }
        public List<AuthProviderViewModel> lst_Social { get; set; }

    }
}
