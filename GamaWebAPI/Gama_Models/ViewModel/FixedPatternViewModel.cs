using System;
using System.Collections.Generic;

#nullable disable

namespace Gama_Model.ViewModel
{
    public partial class FixedPatternViewModel
    {
        public FixedPatternViewModel()
        {
        }

        public int ID { get; set; }
        public string FPNo { get; set; }
        public int CustomerID { get; set; }
        public string Description { get; set; }

        public string CustomerName { get; set; }
        public CustomerViewModel Customer { get; set; }
    }
}
