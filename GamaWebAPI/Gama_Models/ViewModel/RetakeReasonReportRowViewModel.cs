using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

#nullable disable

namespace Gama_Model.ViewModel
{
    public partial class RetakeReasonReportRowViewModel
    {
        public Guid ID { get; set; }
        public String FPNo { get; set; }
        public string Coverage { get; set; }
        public String RTNo { get; set; }
        public String Location { get; set; }
        public String Segment { get; set; }
        public String RetakeReason { get; set; }
        public String ReportNo { get; set; }
        public DateTime ReportDate { get; set; }
        public DateTime DateOfTest { get; set; }
        public int? TechnicianID { get; set; }
        public String UserName { get; set; }     
    }
}
