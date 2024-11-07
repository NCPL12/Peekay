using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace Gama_WebAPI.Models
{
    public partial class FilmStockReportRow
    {
        public Guid ID { get; set; }
        [NotMapped]
        public DateTime Date { get; set; }

        [NotMapped]
        public float OpeningStock { get; set; }

        [NotMapped]
        public float SentToHO { get; set; }

        [NotMapped]
        public float Consumed { get; set; }

        [NotMapped]
        public float ReceivedFromHO { get; set; }

        [NotMapped]
        public float ClosingStock { get; set; }
    }
}
