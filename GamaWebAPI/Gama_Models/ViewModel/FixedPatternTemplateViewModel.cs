using System;
using System.Collections.Generic;

#nullable disable

namespace Gama_Model.ViewModel
{
    public partial class FixedPatternTemplateViewModel
    {
        public FixedPatternTemplateViewModel()
        {            
        }

        public int ID { get; set; }
        public int? FixedPatternID { get; set; }
        public int CoverageID { get; set; }

        public List<FPTemplateRowViewModel> FPTemplateRows { get; set; }

        public FixedPatternViewModel FixedPattern { get; set; }
        public CoverageViewModel Coverage { get; set; }

        public List<FPTemplateRowViewModel> Added { get; set; }
        public List<FPTemplateRowViewModel> Changed { get; set; }
        public List<FPTemplateRowViewModel> Deleted { get; set; }
    }
}
