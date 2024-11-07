using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

#nullable disable

namespace Gama_Model.ViewModel
{
    public partial class ObservationViewModel
    {
        public ObservationViewModel()
        {
            IsChecked = false;
        }
        public int ID { get; set; }
        public string Value { get; set; }
        public bool IsChecked { get; set; }
    }
}
