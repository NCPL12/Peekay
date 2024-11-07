using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable

namespace Gama_WebAPI.Models
{
    public partial class RetakeReason
    {
        public RetakeReason()
        {
            RGReportRows = new HashSet<RGReportRow>();
        }

        public int ID { get; set; }
        public string Value { get; set; }

        public virtual ICollection<RGReportRow> RGReportRows { get; set; }

        public static RetakeReason getRetakeReasons(string retakeReason, RadiographyContext ctx)
        {
            return ctx.RetakeReasons.FirstOrDefault(p => p.Value.ToUpper() == retakeReason.ToUpper());
        }
    }
}
