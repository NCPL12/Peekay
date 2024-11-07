using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace Gama_Model.ViewModel
{
    public partial class FixedPatternPerformanceRowViewModel
    {
        public Guid ID { get; set; }       
        public String FPNo { get; set; }
        public String RTNo { get; set; }
        public String Coverage { get; set; }
        public String HeatNo { get; set; }
        public String ReportNo { get; set; }
        public DateTime Date { get; set; }
        public IEnumerable<LocationClassViewModel> Locations { get; set; }
    }
}
