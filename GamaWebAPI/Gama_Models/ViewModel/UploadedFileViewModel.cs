using System;
using System.Collections.Generic;

#nullable disable

namespace Gama_Model.ViewModel
{
    public partial class UploadedFileViewModel
    {
        public UploadedFileViewModel()
        {

        }

        public int ID { get; set; }
        public string FileName { get; set; }
        public string FileType { get; set; }
        public byte[] FileData { get; set; }
        public string FileExtension { get; set; }             
    }
}
