using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

#nullable disable

namespace Gama_WebAPI.Models
{
    public partial class Observation
    {
        public Observation()
        {
            IsChecked = false;
        }
        public int ID { get; set; }
        public string Value { get; set; }

        [NotMapped]
        public bool IsChecked { get; set; }

        public static Observation getObservation(string observationReference, RadiographyContext ctx)
        {
            return ctx.Observations.FirstOrDefault(p => p.Value.ToUpper() == observationReference.ToUpper());
        }
    }
}
