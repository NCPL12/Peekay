using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace Gama_Model.ViewModel
{
    public partial class RTStatusReportRowViewModel
    {
        public Guid ID { get; set; }
        public string FPNo { get; set; }
        public string Coverage { get; set; }
        public string RTNo { get; set; }
        public string ReportTypeNo { get; set; }
        public string Repairs { get; set; }
        public string Retakes { get; set; }
        public string Reshoots { get; set; }
        public string Checkshots { get; set; }
        public DateTime Date { get; set; }
        public string Status { get; set; }
        public int RGReportID { get; set; }
    }
}
