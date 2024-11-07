using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable

namespace Gama_WebAPI.Models
{
    public partial class Foundry
    {
        public Foundry()
        {
            Customers = new HashSet<Customer>();
            FilmTransactions = new HashSet<FilmTransaction>();
            Periods = new HashSet<Period>();
        }

        public int ID { get; set; }
        public string FoundryName { get; set; }
        public string Address { get; set; }
        public string ReportNumberPrefix { get; set; }
        public string ReportTemplate { get; set; }
        public DateTime NextResetDate { get; set; }

        public virtual ICollection<Customer> Customers { get; set; }
        public virtual ICollection<FilmTransaction> FilmTransactions { get; set; }
        public virtual ICollection<Period> Periods { get; set; }

        public Period CurrentPeriod
        {
            get { return Periods.Count == 0 ? null : Periods.First(p => p.StartDate == Periods.Max(q => q.StartDate)); }
        }

        /// <summary>
        /// Gets the next report number for this foundry
        /// </summary>
        /// <param name="ctx">Context under which to give the report number</param>
        /// <returns></returns>
        public String getNextReportNumber(RadiographyContext ctx)
        {
            //period logic - first check whether which is the current period or we need to create a new period
            if (NextResetDate < DateTime.Now)
            {
                //end date the current period, and create a new period
                if (CurrentPeriod != null)
                {
                    CurrentPeriod.EndDate = NextResetDate;
                }
                var newPeriod = new Period
                {
                    StartDate = NextResetDate,
                    Foundry = this,
                    FoundryID = ID,
                };
                Periods.Add(newPeriod);

                //set the next reset date to one year hence
                NextResetDate = NextResetDate.AddYears(1);
                //for ctx to get these changes
                ctx.Foundries.Attach(this);
                ctx.Periods.Add(newPeriod);
                ctx.SaveChanges();
            }

            //fetch immediately from the database, otherwise convert.toint32 will fail
            var reports = ctx.RGReports.Where(p => p.ReportNo.StartsWith(this.ReportNumberPrefix) && p.ReportDate > CurrentPeriod.StartDate).ToList();
            var lastNumber = !reports.Any() ? 0 : reports.Max(p => Convert.ToInt32(p.ReportNo.Replace(ReportNumberPrefix, "")));
            return String.Concat(ReportNumberPrefix, " ", (lastNumber + 1).ToString("D4"));
        }
    }
}
