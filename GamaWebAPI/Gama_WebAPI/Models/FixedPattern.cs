using System;
using System.Collections.Generic;

#nullable disable

namespace Gama_WebAPI.Models
{
    public partial class FixedPattern
    {
        public FixedPattern()
        {
            FinalRTReports = new HashSet<FinalRTReport>();
            FixedPatternTemplates = new HashSet<FixedPatternTemplate>();
            RGReports = new HashSet<RGReport>();
        }

        public int ID { get; set; }
        public string FPNo { get; set; }
        public int CustomerID { get; set; }
        public string Description { get; set; }

        public virtual Customer Customer { get; set; }
        public virtual ICollection<FinalRTReport> FinalRTReports { get; set; }
        public virtual ICollection<FixedPatternTemplate> FixedPatternTemplates { get; set; }
        public virtual ICollection<RGReport> RGReports { get; set; }
    }
}
