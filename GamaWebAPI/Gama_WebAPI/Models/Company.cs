using System;
using System.Collections.Generic;

#nullable disable

namespace Gama_WebAPI.Models
{
    public partial class Company
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string ShortName { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public string WebSite { get; set; }
        public string PhoneNo { get; set; }
        public int? LogoID { get; set; }

        public virtual UploadedFile Logo { get; set; }
    }
}
