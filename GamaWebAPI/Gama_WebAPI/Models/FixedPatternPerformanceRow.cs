using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace Gama_WebAPI.Models
{
    public partial class FixedPatternPerformanceRow
    {
        public Guid ID { get; set; }

        [NotMapped]
        public String FPNo { get; set; }

        [NotMapped]
        public String RTNo { get; set; }

        [NotMapped]
        public String Coverage { get; set; }

        [NotMapped]
        public String HeatNo { get; set; }

        [NotMapped]
        public String ReportNo { get; set; }

        [NotMapped]
        public DateTime Date { get; set; }
        
        public IEnumerable<LocationClass> Locations { get; set; }

    }
}
