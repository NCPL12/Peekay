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
    public class FilmConsumptionReportRowRepository : IFilmConsumptionReportRowRepository
    {
        private RadiographyContext db = new RadiographyContext();
        private readonly IMapper _mapper;

        public FilmConsumptionReportRowRepository(IMapper mapper)
        {
            _mapper = mapper;
        }

        public List<FilmConsumptionReportRowViewModel> GetAllFilmConsumptionReportRows()
        {
            try
            {
                return _mapper.Map<List<FilmConsumptionReportRow>, List<FilmConsumptionReportRowViewModel>>(db.FilmConsumptionReportRows.ToList());
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IEnumerable<FilmConsumptionReportRowViewModel> GetFilmConsumptionReport(int foundryId, DateTime fromDate, DateTime toDate)
        {
            try
            {
                //&& r.RGReport.ReportDate >= fromDate && r.RGReport.ReportDate <= toDate -- Report date is changed to Test date. 28thMay 2015(4th Assignment - TEK009
                //to ensure that time component of the date does not make some dates get excluded
                //toDate = toDate.Date.AddDays(1);

                fromDate = fromDate.Date;
                toDate = toDate.Date.AddDays(1);

                var rgReportRows = db.RGReportRows.Where(r => r.RGReport.ReportDate >= fromDate && r.RGReport.ReportDate <= toDate);

                var intermediate = (from r in rgReportRows.Include(fs => fs.FilmSize).Include(pt => pt.Remark).Include(q => q.Energy)
                                    .Include(rt => rt.RGReport).ThenInclude(r => r.FixedPattern).ThenInclude(c => c.Customer)
                                   .AsEnumerable()
                                    orderby r.RGReport.ReportDate, r.RGReport.ReportNo, r.RGReport.ReportTypeAndNo
                                    let rowFID = r.RGReport.FixedPattern.Customer.FoundryID
                                    where rowFID == (foundryId == -1 ? rowFID : foundryId)
                                    group r by new { r.RGReport, r.RGReport.FixedPattern, r.Energy, r.Remark, r.RGReport.ReportTypeAndNo } into g
                                    select new
                                    {
                                        g.Key,
                                        Area = g.Sum(p => p.FilmSize.Area * p.FilmCount),
                                        AreaAdditionalFilm = g.Sum(p => p.FilmSize.Area * (p.FilmCount - 1)),
                                        AreaSingleFilm = g.Sum(p => p.FilmSize.Area * 1)
                                    }).ToList();

                var intermediateData = intermediate.OrderBy(a => a.Key.RGReport.ReportDate).ThenBy(x => x.Key.Energy.ID);

                return from g in intermediateData
                       select new FilmConsumptionReportRowViewModel
                       {
                           ID = Guid.NewGuid(),
                           ReportNo = g.Key.RGReport.ReportNo,
                           Date = g.Key.RGReport.ReportDate.ToString("dd-MM-yyyy"),
                           DateOfTest = g.Key.RGReport.DateOfTest.ToString("dd-MM-yyyy"),
                           FPNo = g.Key.RGReport.FixedPattern.FPNo,
                           RTNo = g.Key.RGReport.RTNo,
                           ReportTypeAndNo = g.Key.RGReport.ReportTypeAndNo,
                           ReshootNo = g.Key.RGReport.ReshootNo,
                           Energy = g.Key.Energy.Name,
                           RowType = g.Key.Remark == null ? string.Empty : g.Key.Remark.Value,
                           Area = g.Area,
                           AreaAdditionalFilm = g.AreaAdditionalFilm,
                           AreaSingleFilm = g.AreaSingleFilm
                       };
            }
            catch (Exception)
            {

                throw;
            }
        }

        public IEnumerable<FilmConsumptionReportRowViewModel> GetCastingHandledReport(int foundryId, DateTime fromDate, DateTime toDate)
        {
            try
            {
                fromDate = fromDate.Date;
                toDate = toDate.Date;

                var rgReport = db.RGReports.Where(d => d.DateOfTest >= fromDate && d.DateOfTest <= toDate);

                var intermediate = (from r in rgReport.Include(p => p.RGReportRows).ThenInclude(fs => fs.FilmSize).Include(q => q.FixedPattern).ThenInclude(c => c.Customer)
                                    .AsEnumerable()
                                    orderby r.DateOfTest
                                    let rowFID = r.FixedPattern.Customer.FoundryID
                                    where rowFID == (foundryId == -1 ? rowFID : foundryId)
                                    select new
                                    {
                                        r,
                                        r.RGReportRows,
                                        r.FixedPattern,
                                        filmSizeArea = r.RGReportRows.Select(q => q.FilmSize.Area * q.FilmCount).Sum(),
                                        AreaInCo = r.RGReportRows.Count == 0 ? 0 : r.RGReportRows.Where(q => q.EnergyID == 1).Select(a => a.FilmSize.Area * a.FilmCount).DefaultIfEmpty(0).Sum(),
                                        AreaInIr = r.RGReportRows.Count == 0 ? 0 : r.RGReportRows.Where(q => q.EnergyID == 2).Select(a => a.FilmSize.Area * a.FilmCount).DefaultIfEmpty(0).Sum()
                                    }).ToList();

                return from g in intermediate
                       select new FilmConsumptionReportRowViewModel
                       {
                           ID = Guid.NewGuid(),
                           ReportNo = g.r.ReportNo,
                           Date = g.r.ReportDate.ToString("dd-MM-yyyy"),
                           DateOfTest = g.r.DateOfTest.ToString("dd-MM-yyyy"),
                           FPNo = g.r.FixedPattern.FPNo,
                           RTNo = g.r.RTNo,
                           ReportTypeAndNo = g.r.ReportTypeAndNo,
                           ReshootNo = g.r.ReshootNo,
                           Area = g.filmSizeArea,
                           AreaInCo = g.r.ReshootNo == 0 ? g.AreaInCo : 0,
                           AreaInIr = g.r.ReshootNo == 0 ? g.AreaInIr : 0
                       };
            }
            catch (Exception)
            {

                throw;
            }
        }

        public IEnumerable<FilmConsumptionReportRowViewModel> GetCastingHistoryReport(int foundryId, string RTNo, string HeatNo, string fpNo, int? coverageId)
        {
            try
            {
                var rgReport = db.RGReports.Where(r => (RTNo == string.Empty || r.RTNo.Contains(RTNo))
                                    && (HeatNo == string.Empty || r.HeatNo.Contains(HeatNo))
                                    && ((fpNo == string.Empty && (coverageId == null || coverageId == -1))
                                        || (r.CoverageID == coverageId && r.FixedPattern.FPNo.Contains(fpNo))));

                var intermediate = (from r in rgReport.Include(p => p.RGReportRows).ThenInclude(fs => fs.FilmSize).Include(q => q.FixedPattern).ThenInclude(c => c.Customer)
                                    .AsEnumerable()
                                    let rowFID = r.FixedPattern.Customer.FoundryID
                                    where rowFID == (foundryId == -1 ? rowFID : foundryId)
                                    select new
                                    {
                                        r,
                                        r.RGReportRows,
                                        r.FixedPattern,
                                        filmSizeArea = r.RGReportRows.Select(q => q.FilmSize.Area * q.FilmCount).Sum(),
                                        AreaInCo = r.RGReportRows.Count == 0 ? 0 : r.RGReportRows.Where(q => q.EnergyID == 1).Select(a => a.FilmSize.Area * a.FilmCount).DefaultIfEmpty(0).Sum(),
                                        AreaInIr = r.RGReportRows.Count == 0 ? 0 : r.RGReportRows.Where(q => q.EnergyID == 2).Select(a => a.FilmSize.Area * a.FilmCount).DefaultIfEmpty(0).Sum()
                                    }).ToList();

                return from g in intermediate
                       select new FilmConsumptionReportRowViewModel
                       {
                           ID = Guid.NewGuid(),
                           ReportNo = g.r.ReportNo,
                           Date = g.r.ReportDate.ToString("dd-MM-yyyy"),
                           DateOfTest = g.r.DateOfTest.ToString("dd-MM-yyyy"),
                           FPNo = g.r.FixedPattern.FPNo,
                           RTNo = g.r.RTNo,
                           ReportTypeAndNo = g.r.ReportTypeAndNo,
                           ReshootNo = g.r.ReshootNo,
                           Area = g.filmSizeArea,
                           AreaInCo = g.r.ReshootNo == 0 ? g.AreaInCo : 0,
                           AreaInIr = g.r.ReshootNo == 0 ? g.AreaInIr : 0
                       };
            }
            catch (Exception)
            {

                throw;
            }
        }

        public FilmConsumptionReportRowViewModel GetFilmConsumptionReportRow(int id)
        {
            try
            {
                FilmConsumptionReportRow filmConsumptionReportRow = db.FilmConsumptionReportRows.Find(id);
                FilmConsumptionReportRowViewModel filmConsumptionReportRowViewModel = _mapper.Map<FilmConsumptionReportRowViewModel>(filmConsumptionReportRow);
                return filmConsumptionReportRowViewModel;
            }
            catch (Exception)
            {

                throw;
            }
        }

        public List<RGReportViewModel> GetRGReportsOnRtNoAndReshootNoForReport(String RtNo, int ReshootNo)
        {
            List<RGReport> rgReports = db.RGReports.Where(r => r.ReshootNo == ReshootNo &&
                                                   r.RTNo == RtNo).Include(p => p.RGReportRows).ThenInclude(fs => fs.FilmSize).ToList();
            List<RGReportViewModel> rGReportViewModels = new List<RGReportViewModel>();

            foreach (RGReport rGReport in rgReports)
            {
                RGReportViewModel rgReportViewModel = _mapper.Map<RGReportViewModel>(rGReport);
                rGReportViewModels.Add(rgReportViewModel);
            }

            return rGReportViewModels;
        }

        public IEnumerable<FilmConsumptionReportRowViewModel> GetCastingHandledReportTest(int foundryId, DateTime fromDate, DateTime toDate)
        {
            try
            {
                fromDate = fromDate.Date;
                toDate = toDate.Date;
                db.ChangeTracker.LazyLoadingEnabled = false;

                RadiographyContext dbnew = new RadiographyContext();

                var intermediate = (from r in db.RGReports.Where(d => d.DateOfTest >= fromDate && d.DateOfTest <= toDate).Include(p => p.RGReportRows)
                                    .ThenInclude(fs => fs.FilmSize).Include(q => q.FixedPattern).ThenInclude(c => c.Customer)
                                    .AsEnumerable()
                                    orderby r.DateOfTest
                                    let rowFID = r.FixedPattern.Customer.FoundryID
                                    where rowFID == (foundryId == -1 ? rowFID : foundryId)
                                    select new
                                    {
                                        r,
                                        r.RGReportRows,
                                        r.FixedPattern,
                                        filmSizeArea = r.RGReportRows.Select(q => q.FilmSize.Area * q.FilmCount).Sum(),
                                        AreaInCo = r.RGReportRows.Count == 0 ? 0 : r.RGReportRows.Where(q => q.EnergyID == 1).Select(a => a.FilmSize.Area * a.FilmCount).DefaultIfEmpty(0).Sum(),
                                        AreaInIr = r.RGReportRows.Count == 0 ? 0 : r.RGReportRows.Where(q => q.EnergyID == 2).Select(a => a.FilmSize.Area * a.FilmCount).DefaultIfEmpty(0).Sum(),
                                        RgReports = dbnew.RGReports.Where(p => p.ReshootNo == (r.ReshootNo - 1) && p.RTNo == r.RTNo).Include(p => p.RGReportRows).ToList()
                                    }).ToList();

                return from g in intermediate
                       select new FilmConsumptionReportRowViewModel
                       {
                           ID = Guid.NewGuid(),
                           ReportNo = g.r.ReportNo,
                           Date = g.r.ReportDate.ToString("dd-MM-yyyy"),
                           DateOfTest = g.r.DateOfTest.ToString("dd-MM-yyyy"),
                           FPNo = g.r.FixedPattern.FPNo,
                           RTNo = g.r.RTNo,
                           ReportTypeAndNo = g.r.ReportTypeAndNo,
                           ReshootNo = g.r.ReshootNo,
                           Area = g.filmSizeArea,
                           AreaInCo = g.r.ReshootNo == 0 ? g.AreaInCo : 0,
                           AreaInIr = g.r.ReshootNo == 0 ? g.AreaInIr : 0,
                           RGReports = _mapper.Map<List<RGReport>, List<RGReportViewModel>>(g.RgReports.ToList())
                       };
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
