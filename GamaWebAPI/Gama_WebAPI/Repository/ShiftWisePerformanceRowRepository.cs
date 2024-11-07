using AutoMapper;
using Gama_Model.ViewModel;
using Gama_WebAPI.Models;
using Gama_WebAPI.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Gama_WebAPI.Repository
{
    public class ShiftWisePerformanceRowRepository : IShiftWisePerformanceRowRepository
    {
        private RadiographyContext db = new RadiographyContext();
        private readonly IMapper _mapper;

        public ShiftWisePerformanceRowRepository(IMapper mapper)
        {
            _mapper = mapper;
        }

        public IEnumerable<ShiftWisePerformanceRowViewModel> GetShiftWisePerformanceReport(DateTime fromDate, DateTime toDate, int technicianId = -1)
        {
            try
            {
                fromDate = fromDate.Date;
                toDate = toDate.Date.AddDays(1);

                var retake = db.Remarks.Single(p => p.Value == "RETAKE");

                //fetch from database, grouping can cause include to fail silently
                var intermediate1 = (from r in db.RGReportRows
                                        .Include("FilmSize")
                                        .Include("Technician")
                                        .Include("Remark")
                                        .Include("RGReport")
                                        .Include("RGReport.Shift")
                                     orderby r.RGReport.ReportDate, r.RGReport.Shift
                                     where r.Technician.ID == (technicianId == -1 ? r.Technician.ID : technicianId)
                                     && r.RGReport.ReportDate >= fromDate && r.RGReport.ReportDate <= toDate
                                     select r).ToList();

                var intermediate2 = from r in intermediate1
                                    group r by new
                                    {
                                        Date = r.RGReport.ReportDate.Date,
                                        r.RGReport.Shift
                                    } into g
                                    select g;

                //process and structure
                var report = (from g in intermediate2
                              let total = g.Sum(p => p.FilmCount)
                              let retakeCollection = g.Where(p => p.Remark != null).Where(p => p.Remark.ID == retake.ID)
                              let retakes = retakeCollection.Sum(p => p.FilmCount)
                              let totalArea = g.Sum(p => p.FilmSize.Area * p.FilmCount)
                              let retakeArea = retakeCollection.Sum(p => p.FilmSize.Area * p.FilmCount)
                              select new ShiftWisePerformanceRowViewModel
                              {
                                  ID = Guid.NewGuid(),
                                  Technicians = String.Join(",", g.Select(p => p.Technician.Name).Distinct().ToList()),
                                  Date = g.Key.Date.ToString("dd-MM-yyyy"),
                                  Shift = g.Key.Shift.Value,
                                  FilmAreaRows = (from f in g
                                                  group f by f.FilmSize into fg
                                                  select new FilmAreaRowViewModel
                                                  {
                                                      ID = Guid.NewGuid(),
                                                      FilmSize = fg.Key.Name,
                                                      Total = fg.Sum(p => p.FilmCount),
                                                      RT = fg.Where(p => p.Remark != null).Where(p => p.Remark.ID == retake.ID).Sum(p => p.FilmCount)
                                                  }).ToList(),
                                  TotalFilmsTaken = total,
                                  TotalRetakes = retakes,
                                  RTPercent = (retakes * 10000 / total) / 100.0,
                                  RTPercentByArea = (retakeArea * 10000 / totalArea) / 100.0
                              }).ToList();

                //fill parent guids in child rows
                foreach (var row in report)
                {
                    foreach (var fa in row.FilmAreaRows)
                    {
                        fa.ShiftWisePerformanceRowID = row.ID;
                    }
                }

                return report;
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
