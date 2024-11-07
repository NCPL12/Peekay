using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace Gama_Model.ViewModel
{
    public partial class SegmentClassViewModel
    {
        public Guid ID { get; set; }
        public String Segment { get; set; }
        public String Observations { get; set; }
        public string RemarkText { get; set; }
        public Guid LocationID { get; set; }
    }
}
