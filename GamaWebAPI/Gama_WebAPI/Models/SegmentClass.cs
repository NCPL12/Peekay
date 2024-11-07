using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace Gama_WebAPI.Models
{
    public partial class SegmentClass
    {
        public Guid ID { get; set; }

        [NotMapped]
        public String Segment { get; set; }

        [NotMapped]
        public String Observations { get; set; }

        [NotMapped]
        public string RemarkText { get; set; }

        [NotMapped]
        public Guid LocationID { get; set; }
    }
}
