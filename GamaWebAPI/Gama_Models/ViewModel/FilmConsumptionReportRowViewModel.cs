using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace Gama_Model.ViewModel
{
    public partial class FilmConsumptionReportRowViewModel
    {
        public Guid ID { get; set; }      
        public String ReportNo { get; set; }        
        public String Date { get; set; }        
        public String FPNo { get; set; }        
        public String ReportTypeAndNo { get; set; }        
        public String RTNo { get; set; }        
        public String Energy { get; set; }        
        public String RowType { get; set; }        
        public float Area { get; set; }        
        public float AreaSingleFilm { get; set; }        
        public float AreaAdditionalFilm { get; set; }       
        public int ReshootNo { get; set; }        
        public float AreaInCo { get; set; }       
        public float AreaInIr { get; set; }        
        public String DateOfTest { get; set; }

        public List<RGReportViewModel> RGReports { get; set; }
    }
}
