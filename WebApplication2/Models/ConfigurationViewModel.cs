using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class ConfigurationViewModel
    {
        public Nullable<int> ConfigurationId { get; set;}
        public string ConfigurationSetting { get; set; }


       // GeneralSettings........
        public Nullable<int> GenralId { get; set; }
        [Display (Name = "Site Title")]
        public string SiteTitle { get; set; }
        [Display(Name = "Meta Title")]
        public string MetaTitle { get; set; }
        [Display(Name = "Meta Description")]
        public string MetaDescription { get; set; }
        [Display(Name = "Meta Tags")]
        public string MetaTags { get; set; }
        [Display(Name = "Meta Author")]
        public string MetaAuthor { get; set; }
        [Display(Name = "Homepage HTML")]
        public string HomepageHTML { get; set; }
        [Display(Name = "Footer HTML")]
        public string FooterHTML { get; set; }
        [Display(Name = "Analytics Code")]
        public string AnalyticsCode { get; set; }
        [Display(Name = "Logo Image")]
        public string LogoImage { get; set; }
        [Display(Name = "Fav Icon")]
        public string FavIcon { get; set; }
       

        //EmailSettings......
        public Nullable<int> EmailId { get; set; }
        [Display(Name = "Mail Sending Component")]
        public string MailSendingComponent { get; set; }
        [Display(Name = "Email Address")]
        public string EmailAddress { get; set; }
        [Display(Name = "Email Name")]
        public string EmailName { get; set; }
        [Display(Name = "SMTP Server")]
        public string SMTPServer { get; set; }
        [Display(Name = "SMTP Username")]
        public string SMTPUsername { get; set; }
        [Display(Name = "SMTP Password")]
        public string SMTPPassword { get; set; }
        [Display(Name = "SMTP Port")]
        public string SMTPPort { get; set; }
        [Display(Name = "SMTP Encryption")]
        public string SMTPEncryption { get; set; }


        //upload setting......
        public Nullable<int> UploadId { get; set; }
        [Display(Name = "Upload Component")]
        public string UploadComponent { get; set; }
        [Display(Name = "Upload DirectoryPath")]
        public string UploadDirectoryPath { get; set; }
        [Display(Name = "Max ImageSize")]
        public string MaxImageSize { get; set; }
        [Display(Name = "Max FileSize")]
        public string MaxFileSize { get; set; }
        [Display(Name = "Images Extension")]
        public string ImagesExtension { get; set; }
        [Display(Name = "Files Extension")]
        public string FilesExtension { get; set; }
        [Display(Name = "File Extension Blacklist")]
        public string FileExtensionBlacklist { get; set; }


        public int SecurityId { get; set; }
        [Display(Name = "Public Registration Enable")]
        public Boolean PublicRegistrationEnable { get; set; }
        [Display(Name = "Default Role")]
        public int DefaultRole { get; set; }
        [Display(Name = "Email Confirmation")]
        public Boolean EmailConfirmation { get; set; }
        [Display(Name = "Recaptcha SiteKey")]
        public string RecaptchaSiteKey { get; set; }
        [Display(Name = "Recaptcha SecretKey")]
        public string RecaptchaSecretKey { get; set; }
        [Display(Name = "Recaptcha Enabled")]
        public Boolean RecaptchaEnabled { get; set; }
        [Display(Name = "Google MapsAPI")]
        public string GoogleMapsAPI { get; set; }


        public Nullable<int> AppId { get; set; }
        public DateTime CreateDate { get; set; }
        public Boolean IsTrash { get; set; }

    }
}
