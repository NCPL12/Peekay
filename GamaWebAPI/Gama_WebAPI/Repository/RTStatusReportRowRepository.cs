using AutoMapper;
using Gama_Model.ViewModel;
using Gama_WebAPI.Models;
using Gama_WebAPI.Repository.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Repository
{
    public class RTStatusReportRowRepository : IRTStatusReportRowRepository
    {
        private RadiographyContext db = new RadiographyContext();
        private readonly IMapper _mapper;

        public RTStatusReportRowRepository(IMapper mapper)
        {
            _mapper = mapper;
        }

        public IEnumerable<RTStatusReportRowViewModel> GetAllRTStatusReportRows(int foundryId, DateTime? fromDate, DateTime? toDate, string RTNo, string HeatNo, string fpNo, int? coverageId)
        {
            try
            {
                //from date and to date to not consider time
                if (fromDate != default(DateTime))
                    fromDate = ((DateTime)fromDate).Date;
                else
                    fromDate = null;

                if (toDate != default(DateTime))
                    toDate = ((DateTime)toDate).Date.AddDays(1);
                else
                    toDate = null;

                var rgReport = db.RGReports.Where(r => (fromDate == null || r.ReportDate >= fromDate)
                                    && (toDate == null || r.ReportDate < toDate)
                                    && (RTNo == string.Empty || r.RTNo.Contains(RTNo))
                                    && (HeatNo == string.Empty || r.HeatNo.Contains(HeatNo)));

                var intermediate = (from r in rgReport.Include(p => p.RGReportRows).ThenInclude(pt => pt.Remark).Include(q => q.FixedPattern).Include(r => r.FixedPattern.Customer)
                                    .Include(r => r.Status).Include(s => s.Coverage).AsEnumerable()
                                    let rowFId = r.FixedPattern.Customer.FoundryID
                                    where rowFId == (foundryId == -1 ? rowFId : foundryId)
                                    && ((fpNo == string.Empty && (coverageId == null || coverageId == -1))
                                        || (r.CoverageID == coverageId && r.FixedPattern.FPNo.Contains(fpNo)))
                                    group r by new { r.FixedPattern, r.RTNo, r.Coverage } into g
                                    let allrows = g.SelectMany(p => p.RGReportRows)
                                                    .Where(p => p.Remark != null) //don't count the rows with blank remarks
                                    let allLatestRows = allrows.Where(p => allrows
                                                                            .Where(r => r.Location == p.Location &&
                                                                                    r.Segment == p.Segment &&
                                                                                    r.RGReport.ReportDate > p.RGReport.ReportDate).Count() == 0)
                                    select new
                                    {
                                        ID = Guid.NewGuid(),
                                        FPNo = g.Key.FixedPattern.FPNo,
                                        Coverage = g.Key.Coverage,
                                        RTNo = g.Key.RTNo,
                                        Date = g.OrderByDescending(p => p.ReportDate).FirstOrDefault().ReportDate,
                                        Repairs = allLatestRows.Where(p => p.Remark.Value == "REPAIR").Count(),
                                        Retakes = allLatestRows.Where(p => p.Remark.Value == "RETAKE").Count(),
                                        Reshoots = allLatestRows.Where(p => p.Remark.Value == "RESHOOT").Count(),
                                        Checkshots = allLatestRows.Where(p => p.Remark.Value == "CHECKSHOT").Count(),
                                        Status = g.OrderByDescending(p => p.ReportDate).FirstOrDefault().Status.Status
                                    }).ToList();


                return from r in intermediate
                       select new RTStatusReportRowViewModel
                       {
                           ID = r.ID,
                           FPNo = r.FPNo,
                           Coverage = r.Coverage.CoverageName,
                           RTNo = r.RTNo,
                           Date = r.Date,
                           Repairs = r.Repairs.ToString(),
                           Retakes = r.Retakes.ToString(),
                           Reshoots = r.Reshoots.ToString(),
                           Checkshots = r.Checkshots.ToString(),
                           Status = r.Status
                       };
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
