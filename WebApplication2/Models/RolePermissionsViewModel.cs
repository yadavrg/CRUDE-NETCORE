using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace WebApplication2.Models
{
    public class RolePermissionsViewModel
    {
        [Display(Name = "ID")]
        public Nullable<int> PermissionID { get; set; }

        [Display(Name = "Role ID")]
        public Nullable<int> RoleID { get; set; }

        [Display(Name = "Segment ID")]
        public Nullable<int> SegmentID { get; set; }

        [Display(Name = "Public Grant Setting")]
        public Nullable<int> PublicGrantSet { get; set; }
        public List<int> lst_PublicGrantSet { get; set; }

        [Display(Name = "Public Deny Setting")]
        public Nullable<int> PublicDenySet { get; set; }
        public List<int> lst_PublicDenySet { get; set; }

        [Display(Name = "Private Grant Setting")]
        public Nullable<int> PrivateGrantSet { get; set; }
        public List<int> lst_PrivateGrantSet { get; set; }

        [Display(Name = "Private Deny Setting")]
        public Nullable<int> PrivateDenySet { get; set; }
        public List<int> lst_PrivateDenySet { get; set; }


        [Display(Name = "SegmentName")]
        public string SegmentName { get; set; }

        [Display(Name = "RoleName")]
        public string RoleName { get; set; }
    }
}
