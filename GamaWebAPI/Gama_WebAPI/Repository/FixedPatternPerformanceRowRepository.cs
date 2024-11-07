using AutoMapper;
using Gama_Model.ViewModel;
using Gama_WebAPI.Models;
using Gama_WebAPI.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Repository
{
    public class FixedPatternPerformanceRowRepository : IFixedPatternPerformanceRowRepository
    {
        private RadiographyContext db = new RadiographyContext();
        private readonly IMapper _mapper;

        public FixedPatternPerformanceRowRepository(IMapper mapper)
        {
            _mapper = mapper;
        }

        public List<FixedPatternPerformanceRowViewModel> GetFixedPatternPerformanceReport(string fpNo, bool like, Guid userId)
        {
            try
            {
                #region # Get foundry ID for logged In user
                UserManagerRepository userManagerRepository = new UserManagerRepository(_mapper);
                UserViewModel user = userManagerRepository.GetUser(userId);
                var foundryID = userManagerRepository.GetFoundryIDForUser(user);
                #endregion

                var role = user.RoleName;
                var customerComapny = user.CustomerName;

                //fetch required rows from database first, then form the complex object - linq to entities doesn't support
                //creating complex objects directly
                var rows = (from r in db.RGReportRows
                            where r.RGReport != null &&
                            ((r.RGReport.FixedPattern.FPNo == fpNo && !like) || (r.RGReport.FixedPattern.FPNo.Contains(fpNo) && like)) &&
                            r.RGReport.FixedPattern.Customer.FoundryID == (foundryID ?? r.RGReport.FixedPattern.Customer.FoundryID) &&
                            (role != "customer" || r.RGReport.FixedPattern.Customer.CustomerName == customerComapny)
                            //ensure that the report has at least one defect - 21-Oct-2012: not any more
                            //r.RGReport.RGReportRows.Where(p => (p.Observations ?? "").Trim() != "NSD").Count() > 0  // issue 0000111
                            select new
                            {
                                r.RGReport.FixedPattern.FPNo,
                                r.RGReport.RTNo,
                                r.RGReport.ReportNo,
                                r.RGReport.Coverage.CoverageName,
                                r.RGReport.HeatNo,
                                r.RGReport.ReportDate,
                                Location = r.Location.Trim(),
                                Segment = r.Segment.Trim(),
                                r.Observations,
                                Remark = r.Remark
                            }).ToList();

                var report = (from r in rows
                              orderby r.RTNo, r.ReportDate
                              group r by new { r.FPNo, r.RTNo, r.ReportNo, r.CoverageName, r.HeatNo, r.ReportDate } into g
                              select new FixedPatternPerformanceRowViewModel
                              {
                                  ID = Guid.NewGuid(),
                                  FPNo = g.Key.FPNo,
                                  RTNo = g.Key.RTNo,
                                  Coverage = g.Key.CoverageName ?? string.Empty,
                                  HeatNo = g.Key.HeatNo ?? string.Empty,
                                  ReportNo = g.Key.ReportNo,
                                  Date = g.Key.ReportDate,
                                  Locations = (from rep in g
                                               group rep by new { rep.Location } into repg
                                               select new LocationClassViewModel
                                               {
                                                   ID = Guid.NewGuid(),
                                                   Location = repg.Key.Location,
                                                   Segments = (from row in repg.Select(p => new { p.Segment, p.Observations, p.Remark }).ToArray()
                                                               group row by new { row.Segment, row.Observations, row.Remark } into segg
                                                               select new SegmentClassViewModel
                                                               {
                                                                   ID = Guid.NewGuid(),
                                                                   Segment = segg.Key.Segment,
                                                                   Observations = segg.Key.Observations,
                                                                   RemarkText = segg.Key.Remark != null ? segg.Key.Remark.Value : string.Empty

                                                               }).ToList()
                                               }).ToList()
                              }).ToList();

                #region update the guids for childs

                foreach (var row in report)
                {
                    foreach (var loc in row.Locations)
                    {
                        loc.FixedPatternPerformanceRowID = row.ID;
                        foreach (var seg in loc.Segments)
                        {
                            seg.LocationID = loc.ID;
                        }
                    }
                }

                #endregion

                return report;
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
