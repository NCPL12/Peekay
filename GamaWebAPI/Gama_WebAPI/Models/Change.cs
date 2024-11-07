using System;
using System.Collections.Generic;

#nullable disable

namespace Gama_WebAPI.Models
{
    public partial class Change
    {
        public int ID { get; set; }
        public string What { get; set; }
        public string Where { get; set; }
        public DateTime When { get; set; }
        public string FromValue { get; set; }
        public string ToValue { get; set; }
        public string ByWhom { get; set; }
        public string Why { get; set; }
    }
}
