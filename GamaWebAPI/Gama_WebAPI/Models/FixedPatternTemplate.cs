using System;
using System.Collections.Generic;

#nullable disable

namespace Gama_WebAPI.Models
{
    public partial class FixedPatternTemplate
    {
        public FixedPatternTemplate()
        {
            FPTemplateRows = new HashSet<FPTemplateRow>();
        }

        public int ID { get; set; }
        public int? FixedPatternID { get; set; }
        public int CoverageID { get; set; }

        public virtual Coverage Coverage { get; set; }
        public virtual FixedPattern FixedPattern { get; set; }
        public virtual ICollection<FPTemplateRow> FPTemplateRows { get; set; }
    }
}
