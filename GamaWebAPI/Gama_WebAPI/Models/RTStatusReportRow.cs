using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace Gama_WebAPI.Models
{
    public partial class RTStatusReportRow
    {
        public Guid ID { get; set; }

        [NotMapped]
        public String FPNo { get; set; }

        [NotMapped]
        public string Coverage { get; set; }

        [NotMapped]
        public String RTNo { get; set; }

        [NotMapped]
        public String ReportTypeNo { get; set; }

        [NotMapped]
        public String Repairs { get; set; }
        [NotMapped]
        public String Retakes { get; set; }
        [NotMapped]
        public String Reshoots { get; set; }
        [NotMapped]
        public String Checkshots { get; set; }

        [NotMapped]
        public string Date { get; set; }

        [NotMapped]
        public string Status { get; set; }
    }
}
