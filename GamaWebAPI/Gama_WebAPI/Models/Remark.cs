using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable

namespace Gama_WebAPI.Models
{
    public partial class Remark
    {
        public Remark()
        {
            RGReportRows = new HashSet<RGReportRow>();
        }

        public int ID { get; set; }
        public string Value { get; set; }

        public virtual ICollection<RGReportRow> RGReportRows { get; set; }

        public static Remark getRemark(string remark, RadiographyContext ctx)
        {
            return ctx.Remarks.FirstOrDefault(p => p.Value.ToUpper() == remark.ToUpper());
        }
    }
}
