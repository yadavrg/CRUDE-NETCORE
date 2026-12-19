using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class SecuritySettingsViewModel
    {
        public int SecurityId { get; set; }
        public Boolean PublicRegistrationEnable { get;set;}
        [Required]
        public int DefaultRole { get; set; }
        public Boolean EmailConfirmation {get;set;}
        public string RecaptchaSiteKey { get; set; }
public string RecaptchaSecretKey { get; set; }
public Boolean RecaptchaEnabled { get; set; }
public string GoogleMapsAPI { get; set; }

public int AppId { get; set; }
public string CreateDate { get; set; }
public Boolean IsTrash { get; set; }

    }
}
