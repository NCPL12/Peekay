using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace Gama_Model.ViewModel
{
    public partial class ShiftWisePerformanceRowViewModel
    {
        public Guid ID { get; set; }
        public String Technicians { get; set; }
        public String Date { get; set; }
        public String Shift { get; set; }
        public int TotalFilmsTaken { get; set; }
        public int TotalRetakes { get; set; }
        public double RTPercent { get; set; }
        public double RTPercentByArea { get; set; }
        public IEnumerable<FilmAreaRowViewModel> FilmAreaRows { get; set; }
    }
}
