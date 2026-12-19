using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class UploadSettingsViewModel
    {
        public Nullable<int> UploadId { get; set; }
        public string UploadComponent { get; set; }
        [Required]
        public string UploadDirectoryPath { get; set; }
        public string MaxImageSize { get; set; }
        public string MaxFileSize { get; set; }
        public string ImagesExtension { get; set; }
        public string FilesExtension { get; set; }
        public string FileExtensionBlacklist { get; set; }
        public Nullable<int> AppId { get; set; }
        public string CreateDate { get; set; }
        public Boolean IsTrash { get; set; }

    }
}
