using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace Gama_Model.ViewModel
{
    public partial class LocationClassViewModel
    {
        public Guid ID { get; set; }
        public String Location { get; set; }
        public Guid FixedPatternPerformanceRowID { get; set; }
        public IEnumerable<SegmentClassViewModel> Segments { get; set; }
    }
}
