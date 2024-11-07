using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable

namespace Gama_WebAPI.Models
{
    public partial class RGStatus
    {
        public RGStatus()
        {
            FinalRTReports = new HashSet<FinalRTReport>();
            RGReports = new HashSet<RGReport>();
        }

        public int ID { get; set; }
        public string Status { get; set; }

        public virtual ICollection<FinalRTReport> FinalRTReports { get; set; }
        public virtual ICollection<RGReport> RGReports { get; set; }

        public static RGStatus getStatus(string status, RadiographyContext ctx)
        {
            return ctx.RGStatuses.First(p => p.Status == status);
        }
    }
}
