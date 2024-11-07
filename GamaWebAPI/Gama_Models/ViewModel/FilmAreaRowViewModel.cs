using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace Gama_Model.ViewModel
{
    public partial class FilmAreaRowViewModel
    {
        public Guid ID { get; set; }       
        public String FilmSize { get; set; }        
        public int Total { get; set; }      
        public int RT { get; set; }        
        public Guid ShiftWisePerformanceRowID { get; set; }
    }
}
