using System;
using System.Collections.Generic;

#nullable disable

namespace Gama_WebAPI.Models
{
    public partial class ThicknessRangeForEnergy
    {
        public int ID { get; set; }
        public double ThicknessFrom { get; set; }
        public double ThicknessTo { get; set; }
        public int EnergyID { get; set; }

        public virtual Energy Energy { get; set; }
    }
}
