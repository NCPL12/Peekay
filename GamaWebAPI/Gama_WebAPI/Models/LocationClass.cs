using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace Gama_WebAPI.Models
{
    public partial class LocationClass
    {
        public Guid ID { get; set; }

        [NotMapped]
        public String Location { get; set; }

        [NotMapped]
        public Guid FixedPatternPerformanceRowID { get; set; }

        public IEnumerable<SegmentClass> Segments { get; set; }
    }
}
