using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable

namespace Gama_WebAPI.Models
{
    public partial class Shift
    {
        public Shift()
        {
            FinalRTReports = new HashSet<FinalRTReport>();
            RGReports = new HashSet<RGReport>();
        }

        public int ID { get; set; }
        public string Value { get; set; }

        public virtual ICollection<FinalRTReport> FinalRTReports { get; set; }
        public virtual ICollection<RGReport> RGReports { get; set; }

        public static Shift getShift(string value, RadiographyContext ctx)
        {
            return ctx.Shifts.First(p => p.Value == value);
        }
    }
}
