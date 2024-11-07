using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

#nullable disable

namespace Gama_Model.ViewModel
{
    public partial class FPTemplateRowViewModel
    {
        public int ID { get; set; }
        public int SlNo { get; set; }
        public string Location { get; set; }
        public string Segment { get; set; }
        public int Thickness { get; set; }
        public int SFD { get; set; }
        public string Designation { get; set; }
        public string Sensitivity { get; set; }
        public string Density { get; set; }
        public int FilmSizeID { get; set; }
        public int FixedPatternTemplateID { get; set; }
        public string ThicknessRange { get; set; }
        public int FilmCount { get; set; }

        public FilmSizeViewModel FilmSize { get; set; }
        public string FilmSizeString { get; set; }
        public string EnergyName { get; set; }
        public int EnergyID { get; set; }
    }
}
