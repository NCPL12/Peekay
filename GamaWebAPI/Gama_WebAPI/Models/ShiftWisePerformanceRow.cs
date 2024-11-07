using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace Gama_WebAPI.Models
{
    public partial class ShiftWisePerformanceRow
    {
        public Guid ID { get; set; }

        [NotMapped]
        public String Technicians { get; set; }

        [NotMapped]
        public String Date { get; set; }
        [NotMapped]
        public String Shift { get; set; }

        [NotMapped]
        public int TotalFilmsTaken { get; set; }
        [NotMapped]
        public int TotalRetakes { get; set; }
        [NotMapped]
        public double RTPercent { get; set; }
        [NotMapped]
        public double RTPercentByArea { get; set; }
        
        [Association("FilmAreaRow", "ID", "ShiftWisePerformanceRowID")]
        public IEnumerable<FilmAreaRow> FilmAreaRows { get; set; }
    }
}
