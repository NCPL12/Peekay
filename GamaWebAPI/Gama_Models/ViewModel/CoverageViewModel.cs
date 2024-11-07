using System;
using System.Collections.Generic;

#nullable disable

namespace Gama_Model.ViewModel
{
    public partial class CoverageViewModel
    {
        public CoverageViewModel()
        {

        }

        public int ID { get; set; }
        public string CoverageName { get; set; }
        public Guid UserId { get; set; }
    }
}
