using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;    

namespace WebApplication2
{
    public class AuthProviderViewModel
    {
        public Nullable<int> ProviderID { get; set; }
        public string ProviderName { get; set; }
        public Boolean Enabled{get;set;}
    public string LogoImage { get; set; }
    public string IconImage { get; set; }
    public string ClientID { get; set; }
    public string ClientSecret { get; set; }
    public string RedirectURLSuccess { get; set; }
    public string RedirectURLFail { get; set; }
    public string ResponseType { get; set; }
    public string Scope { get; set; }
    public Nullable<int> Flags { get; set; }
}
}
