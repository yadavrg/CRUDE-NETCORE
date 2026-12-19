using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class EmailSettingsViewModel
    {
        public Nullable<int> EmailId { get; set; }
        public string MailSendingComponent { get; set; }
        [Required]
        [EmailAddress]
        public string EmailAddress { get; set; }
        public string EmailName { get; set; }
        public string SMTPServer { get; set; }
        public string SMTPUsername { get; set; }
        public string SMTPPassword { get; set; }
        public string SMTPPort { get; set; }
        public string SMTPEncryption { get; set; }
        public Nullable<int> AppId { get; set; }
        public string CreateDate { get; set; }
        public Boolean IsTrash { get; set; }


        public string ToEmail { get; set; }
        public string EmailSubject { get; set; }
        public string EmailBoby { get; set; }



    }
}
