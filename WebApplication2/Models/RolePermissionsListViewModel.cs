using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace WebApplication2.Models
{
    public class RolePermissionsListViewModel
    {
        [Display(Name = "ID")]
        public Nullable<int> PermissionID { get; set; }
        [Display(Name = "Role ID")]
        public Nullable<int> RoleID { get; set; }
        [Display(Name = "Segment ID")]
        public Nullable<int> SegmentID { get; set; }
        [Display(Name = "Public Grant Setting")]
        public Nullable<int> PublicGrantSet { get; set; }
        [Display(Name = "Public Deny Setting")]
        public Nullable<int> PublicDenySet { get; set; }
        [Display(Name = "Private Grant Setting")]
        public Nullable<int> PrivateGrantSet { get; set; }
        [Display(Name = "Private Deny Setting")]
        public Nullable<int> PrivateDenySet { get; set; }


        [Display(Name = "Dropdown Selection")]
        public string DropdownSelection { get; set; }

        public List<RolePermissionsViewModel> lst_RolePermissions { get; set; }

        [Display(Name = "SegmentName")]
        public string SegmentName { get; set; }

        [Display(Name = "RoleName")]
        public string RoleName { get; set; }
    }
}
