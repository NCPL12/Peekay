using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable

namespace Gama_WebAPI.Models
{
    public partial class Energy
    {
        public Energy()
        {
            FinalRTReportRows = new HashSet<FinalRTReportRow>();
            RGReportRows = new HashSet<RGReportRow>();
            ThicknessRangeForEnergies = new HashSet<ThicknessRangeForEnergy>();
        }

        public int ID { get; set; }
        public string Name { get; set; }

        public virtual ICollection<FinalRTReportRow> FinalRTReportRows { get; set; }
        public virtual ICollection<RGReportRow> RGReportRows { get; set; }
        public virtual ICollection<ThicknessRangeForEnergy> ThicknessRangeForEnergies { get; set; }

        public override string ToString()
        {
            return this.Name;
        }

        /// <summary>
        /// Get Energy for a particular Thickness by referencing the thickness-energy mapping
        /// </summary>
        /// <param name="thickness"></param>
        /// <param name="ctx"></param>
        /// <returns></returns>
        public static Energy getEnergyForThickness(int thickness, RadiographyContext ctx)
        {
            return ctx.ThicknessRangeForEnergies.Include(p => p.Energy).First(p => p.ThicknessFrom <= thickness
                                                    && p.ThicknessTo >= thickness)
                                                    .Energy;
        }


        public static Energy getEnergyFromName(String name, RadiographyContext ctx)
        {
            return ctx.Energies.Where(p => p.Name == name).FirstOrDefault();
        }
    }
}
