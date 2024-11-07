using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace Gama_Model.ViewModel
{
    public partial class FilmStockReportRowViewModel
    {
        public Guid ID { get; set; }        
        public DateTime Date { get; set; }        
        public float OpeningStock { get; set; }        
        public float SentToHO { get; set; }        
        public float Consumed { get; set; }        
        public float ReceivedFromHO { get; set; }      
        public float ClosingStock { get; set; }
    }
}
