using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable

namespace Gama_WebAPI.Models
{
    public partial class RGReportRowType
    {
        public RGReportRowType()
        {
            RgreportRows = new HashSet<RGReportRow>();
        }

        public int ID { get; set; }
        public string Value { get; set; }

        public virtual ICollection<RGReportRow> RgreportRows { get; set; }

        public static RGReportRowType getRowType(string rowType, RadiographyContext ctx)
        {
            return ctx.RGReportRowTypes.First(p => p.Value == rowType);
        }
    }
}
