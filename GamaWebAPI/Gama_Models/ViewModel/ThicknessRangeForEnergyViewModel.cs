using System;
using System.Collections.Generic;

#nullable disable

namespace Gama_Model.ViewModel
{
    public partial class ThicknessRangeForEnergyViewModel
    {
        public int ID { get; set; }
        public double ThicknessFrom { get; set; }
        public double ThicknessTo { get; set; }
        public int EnergyID { get; set; }
        public string EnergyName { get; set; }
    }
}
