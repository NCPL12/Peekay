using System;
using System.Collections.Generic;

#nullable disable

namespace Gama_WebAPI.Models
{
    public partial class Period
    {
        public int ID { get; set; }
        public int FoundryID { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public virtual Foundry Foundry { get; set; }
    }
}
