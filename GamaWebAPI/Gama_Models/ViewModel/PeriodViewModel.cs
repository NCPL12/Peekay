using System;
using System.Collections.Generic;

#nullable disable

namespace Gama_Model.ViewModel
{
    public partial class PeriodViewModel
    {
        public int ID { get; set; }
        public int FoundryID { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
