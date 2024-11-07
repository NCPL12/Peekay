using System;
using System.Collections.Generic;

#nullable disable

namespace Gama_Model.ViewModel
{
    public partial class CustomerViewModel
    {
        public CustomerViewModel()
        {
            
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

        public string FoundryName { get; set; }

        public FoundryViewModel Foundry { get; set; }

        public string postedFiles { get; set; }
    }
}
