using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable

namespace Gama_Model.ViewModel
{
    public partial class FoundryViewModel
    {
        public FoundryViewModel()
        {
        }

        public int ID { get; set; }
        public string FoundryName { get; set; }
        public string Address { get; set; }
        public string ReportNumberPrefix { get; set; }
        public string ReportTemplate { get; set; }
        public DateTime NextResetDate { get; set; }
    }
}
