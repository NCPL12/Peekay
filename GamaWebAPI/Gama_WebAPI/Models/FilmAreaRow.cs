using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace Gama_WebAPI.Models
{
    public partial class FilmAreaRow
    {
        public Guid ID { get; set; }

        [NotMapped]
        public String FilmSize { get; set; }

        [NotMapped]
        public int Total { get; set; }

        [NotMapped]
        public int RT { get; set; }

        [NotMapped]
        public Guid ShiftWisePerformanceRowID { get; set; }
    }
}
