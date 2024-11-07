using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable

namespace Gama_WebAPI.Models
{
    public partial class Welder
    {
        public Welder()
        {
            RGReportRows = new HashSet<RGReportRow>();
        }

        public int ID { get; set; }
        public string Name { get; set; }

        public virtual ICollection<RGReportRow> RGReportRows { get; set; }

        public static Welder getWelder(string name, RadiographyContext ctx)
        {
            return ctx.Welders.FirstOrDefault(p => p.Name.ToUpper() == name.ToUpper());
        }
    }
}
