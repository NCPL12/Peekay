using System;
using System.Collections.Generic;
using System.Text;

namespace Gama_Model.ViewModel
{
    public class ChangeLog
    {
        public string Property { get; set; }
        public string oldValue { get; set; }
        public string newValue { get; set; }
        public DateTime dateOfChange { get; set; }
    }
}
