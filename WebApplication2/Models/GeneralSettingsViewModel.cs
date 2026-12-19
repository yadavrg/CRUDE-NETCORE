using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class GeneralSettingsViewModel
    {
        public Nullable<int> GenralId { get; set; }
        [Required]
        public string SiteTitle { get; set; }
        [Required]
        public string MetaTitle { get; set; }
        [Required]
        public string MetaDescription { get; set; }
        public string MetaTags { get; set; }
        public string MetaAuthor { get; set; }
        public string HomepageHTML { get; set; }
        public string FooterHTML { get; set; }
        public string AnalyticsCode { get; set; }
        public string LogoImage { get; set; }
        public string FavIcon { get; set; }
        public Nullable<int> AppId { get; set; }
        public string CreateDate { get; set; }
        public Boolean IsTrash { get; set; }
    }
}
