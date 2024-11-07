using System;
using System.Collections.Generic;

#nullable disable

namespace Gama_WebAPI.Models
{
    public partial class Customer
    {
        public Customer()
        {
            FixedPatterns = new HashSet<FixedPattern>();
        }

        public int ID { get; set; }
        public string CustomerName { get; set; }
        public string ShortName { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public string WebSite { get; set; }
        public string PhoneNo { get; set; }
        public int FoundryID { get; set; }
        public int? LogoID { get; set; }

        public virtual Foundry Foundry { get; set; }
        public virtual UploadedFile Logo { get; set; }
        public virtual ICollection<FixedPattern> FixedPatterns { get; set; }
    }
}
