using AutoMapper;
using Gama_Model.ViewModel;
using Gama_Utilities.Utility;
using Gama_WebAPI.Models;
using Gama_WebAPI.Repository.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Repository
{
    public class RGReportRepository : IRGReportRepository
    {
        private RadiographyContext db = new RadiographyContext();
        private readonly IMapper _mapper;

        public RGReportRepository(IMapper mapper)
        {
            _mapper = mapper;
        }

        public void AddRGReport(RGReportViewModel rgReportModel)
        {
            RGReport rgReport = _mapper.Map<RGReport>(rgReportModel);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.RGReports.Add(rgReport);
                    db.SaveChanges();

                    rgReportModel.ID = rgReport.ID;

                    //Create all template rows
                    CreateUpdateDeleteRGReportRows(rgReportModel, dbContextTransaction, db);

                    dbContextTransaction.Commit();
                }
                catch (Exception ex)
                {
                    dbContextTransaction.Rollback();
                    throw;
                }
            }
        }

        public void DeleteRGReport(int rgReportId)
        {
            RGReport rgReport = db.RGReports.Find(rgReportId);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.RGReports.Remove(rgReport);
                    db.SaveChanges();

                    dbContextTransaction.Commit();
                }
                catch (Exception ex)
                {
                    dbContextTransaction.Rollback();
                    throw;
                }
            }
        }

        public List<RGReportViewModel> GetAllRGReports()
        {
            throw new NotImplementedException();
        }

        public RGReportViewModel GetRGReport(int id)
        {
            RGReportViewModel rgReportViewModel = _mapper.Map<RGReport, RGReportViewModel>(db.RGReports.Where(p => p.ID == id).Include(rr => rr.RGReportRows).ThenInclude(r => r.Remark).Include(rr => rr.RGReportRows)
                .ThenInclude(fs => fs.FilmSize).Include(fp => fp.FixedPattern).ThenInclude(c => c.Customer)
                                                            .ThenInclude(f => f.Foundry).Include(cv => cv.Coverage).Include(s => s.Status).Include(ss => ss.Shift).FirstOrDefault());

            rgReportViewModel.RGReportRows = rgReportViewModel.RGReportRows.OrderBy(o => o.SlNo).ToList();
            return rgReportViewModel;
        }

        public bool RGReportExists(int id)
        {
            throw new NotImplementedException();
        }

        public void UpdateRGReport(RGReportViewModel rgReportModel)
        {
            RGReport rgReport = _mapper.Map<RGReport>(rgReportModel);

            //Update the report date for reshoot reports
            rgReport = UpdateReportDate(rgReport);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.Entry(rgReport).State = EntityState.Modified;
                    db.SaveChanges();

                    //Create all template rows
                    CreateUpdateDeleteRGReportRows(rgReportModel, dbContextTransaction, db);

                    dbContextTransaction.Commit();
                }
                catch (Exception ex)
                {
                    dbContextTransaction.Rollback();
                    throw;
                }
            }
        }

        public IEnumerable<RGReportViewModel> GetRGReportsByDate(int foundryId, DateTime? fromDate, DateTime? toDate, string rtNo, string heatNo, int? coverageId, Guid userId)
        {
            //to ensure that time component of the date does not make some dates get excluded
            if (fromDate != default(DateTime))
                fromDate = ((DateTime)fromDate).Date;
            else
                fromDate = null;

            if (toDate != default(DateTime))
                toDate = ((DateTime)toDate).Date.AddDays(1);
            else
                toDate = null;

            #region # Get foundry ID for logged In user
            UserManagerRepository userManagerRepository = new UserManagerRepository(_mapper);
            UserViewModel user = userManagerRepository.GetUser(userId);
            var foundryID = userManagerRepository.GetFoundryIDForUser(user);
            #endregion

            if (foundryId != -1 && foundryID == null)
                foundryID = foundryId;

            return _mapper.Map<List<RGReport>, List<RGReportViewModel>>(db.RGReports.Include(fp => fp.FixedPattern).ThenInclude(c => c.Customer)
                                                            .ThenInclude(f => f.Foundry).Include(cv => cv.Coverage).Where(p =>
                                                           (p.ReportDate >= fromDate || fromDate == default(DateTime)) &&
                                                           (p.ReportDate <= toDate || toDate == default(DateTime)) &&
                                                           (rtNo == string.Empty || p.RTNo.Contains(rtNo)) &&
                                                           (heatNo == string.Empty || p.HeatNo.Contains(heatNo)) &&
                                                           (coverageId == -1 || p.CoverageID == coverageId) &&
                                                            p.FixedPattern.Customer.Foundry.ID ==
                                                                (foundryID ?? p.FixedPattern.Customer.Foundry.ID)).OrderBy(p => p.ReportDate).ThenBy(p => p.ReportNo).ToList());
        }

        public void CreateUpdateDeleteRGReportRows(RGReportViewModel rgReportModel, IDbContextTransaction transaction, RadiographyContext radiographyContext)
        {
            //Added
            foreach (RGReportRowViewModel rgReportRowViewModel in rgReportModel.Added)
            {
                RGReportRow rgReportRow = _mapper.Map<RGReportRow>(rgReportRowViewModel);
                rgReportRow.RGReport = null;
                rgReportRow.RGReportID = rgReportModel.ID;
                rgReportRow.Thickness = rgReportRowViewModel.ThicknessRange.Contains("-") ? Convert.ToInt32(rgReportRowViewModel.ThicknessRange.Split('-').ToList().Select(p => int.Parse(p.Trim())).Max()) : Convert.ToInt32(rgReportRowViewModel.ThicknessRange);
                rgReportRow.ID = 0;
                rgReportRow.FilmSize = null;
                rgReportRow.Remark = null;
                rgReportRow.Technician = null;
                rgReportRow.Welder = null;
                rgReportRow.Energy = null;
                rgReportRow.RetakeReason = null;
                rgReportRow.RowType = null;
                rgReportRow.RemarkID = rgReportRowViewModel.RemarkID == 0 ? null : rgReportRowViewModel.RemarkID;
                rgReportRow.RetakeReasonID = rgReportRowViewModel.RetakeReasonID == 0 ? null : rgReportRowViewModel.RetakeReasonID;
                rgReportRow.TechnicianID = rgReportRowViewModel.TechnicianID == 0 ? null : rgReportRowViewModel.TechnicianID;
                rgReportRow.WelderID = rgReportRowViewModel.WelderID == 0 ? null : rgReportRowViewModel.WelderID;

                radiographyContext.RGReportRows.Add(rgReportRow);
                radiographyContext.SaveChanges();
            }

            //Deleted
            foreach (RGReportRowViewModel rgReportRowViewModel in rgReportModel.Deleted)
            {
                RGReportRow rgReportRow = _mapper.Map<RGReportRow>(rgReportRowViewModel);
                radiographyContext.RGReportRows.Remove(rgReportRow);
                radiographyContext.SaveChanges();
            }

            //Updated
            foreach (RGReportRowViewModel rgReportRowViewModel in rgReportModel.Changed)
            {
                if (rgReportRowViewModel.ID == 0)
                {
                    RGReportRow rgReportRow = _mapper.Map<RGReportRow>(rgReportRowViewModel);
                    rgReportRow.RGReport = null;
                    rgReportRow.RGReportID = rgReportModel.ID;
                    rgReportRow.Thickness = rgReportRowViewModel.ThicknessRange.Contains("-") ? Convert.ToInt32(rgReportRowViewModel.ThicknessRange.Split('-').ToList().Select(p => int.Parse(p.Trim())).Max()) : Convert.ToInt32(rgReportRowViewModel.ThicknessRange);
                    rgReportRow.ID = 0;
                    rgReportRow.FilmSize = null;
                    rgReportRow.Remark = null;
                    rgReportRow.Technician = null;
                    rgReportRow.Welder = null;
                    rgReportRow.Energy = null;
                    rgReportRow.RetakeReason = null;
                    rgReportRow.RowType = null;
                    rgReportRow.RemarkID = rgReportRowViewModel.RemarkID == 0 ? null : rgReportRowViewModel.RemarkID;
                    rgReportRow.RetakeReasonID = rgReportRowViewModel.RetakeReasonID == 0 ? null : rgReportRowViewModel.RetakeReasonID;
                    rgReportRow.TechnicianID = rgReportRowViewModel.TechnicianID == 0 ? null : rgReportRowViewModel.TechnicianID;
                    rgReportRow.WelderID = rgReportRowViewModel.WelderID == 0 ? null : rgReportRowViewModel.WelderID;

                    radiographyContext.RGReportRows.Add(rgReportRow);
                    radiographyContext.SaveChanges();
                }
                else
                {
                    RGReportRow rgReportRow = _mapper.Map<RGReportRow>(rgReportRowViewModel);
                    rgReportRow.RGReportID = rgReportModel.ID;
                    rgReportRow.Thickness = rgReportRowViewModel.ThicknessRange.Contains("-") ? Convert.ToInt32(rgReportRowViewModel.ThicknessRange.Split('-').ToList().Select(p => int.Parse(p.Trim())).Max()) : Convert.ToInt32(rgReportRowViewModel.ThicknessRange);
                    rgReportRow.RemarkID = rgReportRowViewModel.RemarkID == 0 ? null : rgReportRowViewModel.RemarkID;
                    rgReportRow.RetakeReasonID = rgReportRowViewModel.RetakeReasonID == 0 ? null : rgReportRowViewModel.RetakeReasonID;
                    rgReportRow.TechnicianID = rgReportRowViewModel.TechnicianID == 0 ? null : rgReportRowViewModel.TechnicianID;
                    rgReportRow.WelderID = rgReportRowViewModel.WelderID == 0 ? null : rgReportRowViewModel.WelderID;
                    radiographyContext.Entry(rgReportRow).State = EntityState.Modified;
                }
            }

            radiographyContext.SaveChanges();
        }

        public List<TechniqueViewModel> GetAllTechniques()
        {
            string[] _techniques = new string[] { "SWSI", "DWSI", "SI" };

            List<TechniqueViewModel> techniques = new List<TechniqueViewModel>();
            foreach (string technique in _techniques)
            {
                TechniqueViewModel techniqueViewModel = new TechniqueViewModel { ID = technique, Value = technique };
                techniques.Add(techniqueViewModel);
            }

            return techniques;
        }

        public RGReportViewModel GetEmptyModel()
        {
            RGReportViewModel rgReportViewModel = new RGReportViewModel();
            return rgReportViewModel;
        }

        public RGReportViewModel GetNewRGReport(string strFPNo, string strCoverage, string rtNo, bool isDirectlyReshoot, Guid userId)
        {
            #region # Get foundry ID for logged In user
            UserManagerRepository userManagerRepository = new UserManagerRepository(_mapper);
            UserViewModel user = userManagerRepository.GetUser(userId);
            var foundryID = userManagerRepository.GetFoundryIDForUser(user);
            #endregion

            //check if there is an existing report with this combination for this users foundry
            FixedPattern fp = db.FixedPatterns
                                        .FirstOrDefault(p => p.FPNo == strFPNo &&
                                                        p.Customer.Foundry.ID == (foundryID ?? p.Customer.Foundry.ID));
            Coverage coverage = db.Coverages.FirstOrDefault(p => p.CoverageName == strCoverage);

            if (fp == null) return null;
            if (coverage == null) return null;

            int fpID = fp.ID;
            int coverageID = coverage.ID;
            FixedPatternTemplate fpTemplate = GetFixedPatternTemplateForFP(strFPNo, strCoverage);

            //get the latest report in the sequence
            //can't use Last() here, have to use first() since this gets converted into a store query

            var allReports = db.RGReports.Where(p => p.FixedPatternID == fpID &&
                                                  p.CoverageID == coverageID &&
                                                  p.RTNo == rtNo).Include(r => r.RGReportRows).ThenInclude(p => p.Remark).Include(p => p.Status).OrderByDescending(p => p.ID).ToList();

            //first report
            var rgReport = allReports.FirstOrDefault();

            var nextReportNumber = fpTemplate.FixedPattern.Customer.Foundry.getNextReportNumber(db);

            if (rgReport == null)
            {
                //create new report with existing fptemplate
                rgReport = GetRGReport(fpTemplate, rtNo, nextReportNumber, db, isDirectlyReshoot);
                db.RGReports.Add(rgReport);
                db.SaveChanges();
                return _mapper.Map<RGReportViewModel>(rgReport);
            }
            else
            {
                //if this RT no is already complete, then no new report to be created
                if (rgReport.Status != null && rgReport.Status.Status == "COMPLETE") return null;

                //if any remark for the earlier report is pending, return it again
                if (rgReport.RGReportRows.Where(p => p.Remark == null).Count() > 0)
                    return _mapper.Map<RGReportViewModel>(rgReport);

                //else create a new child report
                rgReport = GetRGReport(allReports, nextReportNumber, db);
                db.RGReports.Add(rgReport);
                db.SaveChanges();
                return _mapper.Map<RGReportViewModel>(rgReport);
            }
        }

        public FixedPatternTemplate GetFixedPatternTemplateForFP(string fixedPatternNo, string strCoverage)
        {
            FixedPattern fixedPattern;
            Coverage coverage;

            try
            {
                fixedPattern = db.FixedPatterns.Single(p => p.FPNo == fixedPatternNo);
                coverage = db.Coverages.Single(p => p.CoverageName == strCoverage);
            }
            catch (InvalidOperationException e)
            {
                return null;
            }

            var fpTemplate = db.FixedPatternTemplates.Where(p => p.FixedPatternID == fixedPattern.ID &&
                                                                                           p.CoverageID == coverage.ID).Include(fpt => fpt.FPTemplateRows).ThenInclude(fs => fs.FilmSize)
                                                                                           .Include(fp => fp.FixedPattern).ThenInclude(c => c.Customer)
                                                                                           .ThenInclude(f => f.Foundry).ThenInclude(pd => pd.Periods).FirstOrDefault();

            if (fpTemplate != null)
            {
                return fpTemplate;
            }
            else
            {
                //create a new fixed pattern template for this combination
                fpTemplate = new FixedPatternTemplate() { FixedPattern = fixedPattern, Coverage = coverage };
                db.FixedPatternTemplates.Add(fpTemplate);
                //save the fixed pattern template before sending it back, so that it has an ID
                db.SaveChanges();

                fpTemplate = db.FixedPatternTemplates.Where(p => p.ID == fpTemplate.ID).Include(fpt => fpt.FPTemplateRows).ThenInclude(fs => fs.FilmSize)
                                                                                          .Include(fp => fp.FixedPattern).ThenInclude(c => c.Customer)
                                                                                          .ThenInclude(f => f.Foundry).ThenInclude(pd => pd.Periods).FirstOrDefault();
                return fpTemplate;
            }
        }

        public RGReport GetRGReport(FixedPatternTemplate fpTemplate, string RTNo, string ReportNo, RadiographyContext ctx, bool isDirectlyReshoot)
        {
            RGReport rgReport = new RGReport();
            //shallow copy properties
            fpTemplate.CopyTo(rgReport, "ID");
            rgReport.DateOfTest = rgReport.ReportDate = DateTime.Now;
            rgReport.Shift = Shift.getShift("DAY", ctx); //defaulting so it can be saved
            rgReport.Status = RGStatus.getStatus("CASTING UNDER REPAIR", ctx);
            rgReport.RTNo = RTNo;
            rgReport.ReportNo = ReportNo;

            RGReportRowType freshRowType = RGReportRowType.getRowType("FRESH", ctx);
            if (fpTemplate.FPTemplateRows == null) return null;

            rgReport.RGReportRows = new List<RGReportRow>();


            //some default values as suggested by Shankaran (10-Apr-2012)
            rgReport.Film = "AGFA D7";
            if (fpTemplate.FixedPattern.Customer.FoundryID == 7)
            {
                rgReport.LeadScreen = "0.25mm"; //Default for Leadscreen changed as per NEW requirements shared on 07-Jun-14.
                rgReport.LeadScreenBack = "0.25mm"; //Default for Leadscreen changed as per NEW requirements shared on 07-Jun-14.
            }
            else if (fpTemplate.FixedPattern.Customer.FoundryID == 6)
            {
                rgReport.LeadScreen = "0.125mm"; //Default for Leadscreen changed as per NEW requirements shared on 07-Jun-14.
                rgReport.LeadScreenBack = "0.125mm"; //Default for Leadscreen changed as per NEW requirements shared on 07-Jun-14.
            }

            if (isDirectlyReshoot)
            {
                rgReport.ReportType = "Reshoot";
                rgReport.ReshootNo = 1; //explicitly setting this, even though this is the default value
                rgReport.ReportTypeAndNo = rgReport.ReportType + "-" + rgReport.ReshootNo.ToString();
            }
            else
            {
                rgReport.ReportTypeAndNo = rgReport.ReportType = "Fresh";
                rgReport.ReshootNo = 0; //explicitly setting this, even though this is the default value
            }

            //since this is the first report for this FP and RT No
            rgReport.First = true;
            rgReport.RowsDeleted = false;
            foreach (var row in fpTemplate.FPTemplateRows.OrderBy(p => p.SlNo))
            {
                var rgReportRow = new RGReportRow
                {
                    RowType = freshRowType,
                    Energy = Energy.getEnergyForThickness(row.Thickness, ctx),
                    FilmCount = 1, // default for the new film count
                    Technique = GetAllTechniques()[0].Value
                };
                row.CopyTo(rgReportRow, "ID,FilmSizeString");

                //for future reports, so that ordering can be done on this basis
                rgReportRow.FPSLNo = row.SlNo;

                rgReport.RGReportRows.Add(rgReportRow);
            }

            if (rgReport.RGReportRows.Count == 0)
            {
                rgReport.Source = "Co 60/Ir 192";
                rgReport.SourceSize = "3.2 mm x 3.5 mm/2.7 mm x 1.2 mm";
                rgReport.Viewing = "Single";
                rgReport.EvaluationAsPer = string.Empty;
            }
            else
            {
                if (rgReport.RGReportRows.Select(o => o.EnergyID).Distinct().Count() == 1)
                {
                    RGReportRow RGReportRow = rgReport.RGReportRows.FirstOrDefault();
                    if (RGReportRow.EnergyID == 1)
                    {
                        rgReport.Source = "Co 60";
                        rgReport.SourceSize = "3.2 mm x 3.5 mm";

                        rgReport.LeadScreen = "0.25mm"; //Default for Leadscreen changed as per NEW requirements shared on 05-May-22.
                        rgReport.LeadScreenBack = "0.25mm"; //Default for Leadscreen changed as per NEW requirements shared on 05-May-22.
                    }
                    else
                    {
                        rgReport.Source = "Ir 192";
                        rgReport.SourceSize = "2.7 mm x 1.2 mm";

                        rgReport.LeadScreen = "0.125mm"; //Default for Leadscreen changed as per NEW requirements shared on 05-May-22.
                        rgReport.LeadScreenBack = "0.25mm"; //Default for Leadscreen changed as per NEW requirements shared on 05-May-22.
                    }
                }
                else
                {
                    rgReport.Source = "Co 60/Ir 192";
                    rgReport.SourceSize = "3.2 mm x 3.5 mm/2.7 mm x 1.2 mm";

                    rgReport.LeadScreen = "0.25mm/0.125mm"; //Default for Leadscreen changed as per NEW requirements shared on 05-May-22.
                    rgReport.LeadScreenBack = "0.25mm/0.25mm"; //Default for Leadscreen changed as per NEW requirements shared on 05-May-22.
                }

                rgReport.Viewing = (rgReport.RGReportRows.Any(p => p.FilmCount > 1)) ? "Single And Double" : "Single";

                try
                {
                    int range1 = 0, range2 = 0, range3 = 0;

                    foreach (var row in rgReport.RGReportRows)
                    {
                        var thicknessValue = row.ThicknessRange.Contains("-") ? Convert.ToInt32(row.ThicknessRange.Split('-').ToList().Select(k => int.Parse(k.Trim())).Max()) : Convert.ToInt32(row.ThicknessRange);
                        if (thicknessValue >= 0 && thicknessValue <= 50)
                            range1++;
                        if (thicknessValue >= 51 && thicknessValue <= 114)
                            range2++;
                        if (thicknessValue >= 115 && thicknessValue <= 305)
                            range3++;
                    }

                    var eval = "ASTM";
                    if (range1 > 0)
                        eval = eval + " E446";
                    if (range2 > 0)
                        eval = eval == "ASTM" ? eval + " E186" : eval + " / E186 ";
                    if (range3 > 0)
                        eval = eval == "ASTM" ? eval + " E280" : eval + " / E280 ";

                    rgReport.EvaluationAsPer = eval == "ASTM" ? string.Empty : eval;
                }
                catch
                {
                    rgReport.EvaluationAsPer = string.Empty;
                }
            }

            return rgReport;
        }

        public RGReport GetRGReport(List<RGReport> parentRGReports, string reportNo, RadiographyContext ctx)
        {
            RGReport rgReport = new RGReport();

            if (reportNo == null) throw new ArgumentNullException("reportNo");
            var latestParent = parentRGReports.OrderByDescending(p => p.ReportDate).First();

            //all rows with some remark
            var rows = from r in parentRGReports.SelectMany(p => p.RGReportRows)
                       where r.Remark != null
                       select r;

            //latest row for each location and segment combination
            var latestRows = rows.Where(p => rows != null && !rows.Any(r => r.Location == p.Location &&
                                                                            r.Segment == p.Segment &&
                                                                            r.RGReport.ReportDate > p.RGReport.ReportDate));

            //all those that are not yet acceptable
            var neededRows = latestRows
                             .Where(p => p.Remark.Value != "ACCEPTABLE")
                             .OrderBy(p => p.FPSLNo);

            latestParent.CopyTo(rgReport, "ID,ReportDate,RGReportRows");
            rgReport.ReportDate = DateTime.Now;
            rgReport.ReportNo = reportNo;
            rgReport.RGReportRows = new List<RGReportRow>();
            rgReport.RowsDeleted = false;

            //since this is at least the second report
            rgReport.First = false;

            //categorize this report as reshoot, and assign reshoot number
            rgReport.ReportType = "Reshoot";
            rgReport.ReshootNo = parentRGReports.Max(p => p.ReshootNo) + 1;
            rgReport.ReportTypeAndNo = rgReport.ReportType + "-" + rgReport.ReshootNo.ToString();

            //only those rows to be copied from entire history which do not have acceptable against that particular location and segment
            var slNo = 1;

            foreach (var row in neededRows)
            {
                if (row.Remark.Value == "ACCEPTABLE") continue;

                //row type for this row depends on the corresponding parent rows remarks
                var reportRow = new RGReportRow()
                {
                    RowType = RGReportRowType.getRowType(row.Remark.Value, ctx),
                    Technique = GetAllTechniques()[0].Value
                };
                row.CopyTo(reportRow,
                    "ID,RGReport,Observations,Remark,RemarkText,ObservationsText," +
                    "Technician,TechnicianText,Welder,WelderText,RowType,ReportNo,RetakeReason,RetakeReasonText");
                reportRow.SlNo = slNo++;
                rgReport.RGReportRows.Add(reportRow);
            }

            return rgReport;
        }

        public IEnumerable<string> GetEndCustomerNames(Guid userId)
        {
            #region # Get foundry ID for logged In user
            UserManagerRepository userManagerRepository = new UserManagerRepository(_mapper);
            UserViewModel user = userManagerRepository.GetUser(userId);
            var foundryID = userManagerRepository.GetFoundryIDForUser(user);
            #endregion

            //get the distinct end customer names and send it back
            return db.RGReports.Include(f => f.FixedPattern).ThenInclude(c => c.Customer).Where(p => foundryID == null || p.FixedPattern.Customer.FoundryID == foundryID
                && p.EndCustomerName.ToUpper() != "NULL" && p.EndCustomerName != "-" && p.EndCustomerName != "").Select(p => p.EndCustomerName).Distinct();
        }

        public FinalRTReportViewModel GetFinalRTReport(string rtNo, string filter = "False")
        {
            //get the latest report in the sequence
            //can't use Last() here, have to use first() since this gets converted into a store query
            var rgReport = db.RGReports.Where(p => p.RTNo == rtNo)
                                .Include(p => p.FixedPattern.Customer)
                                .Include(p => p.Status)
                                .Include(p => p.Coverage)
                                .Include(p => p.Shift)
                                .OrderByDescending(p => p.ID).FirstOrDefault();

            var finalReport = new FinalRTReport();
            rgReport.CopyTo(finalReport, "ReportDate,DateOfTest"); //since they are of different types it could cause issues
            finalReport.DateOfTest = rgReport.DateOfTest.ToString("dd-MM-yyyy");
            finalReport.ReportDate = rgReport.ReportDate.ToString("dd-MM-yyyy");

            var finalRows = new List<FinalRTReportRow>();

            //get the latest rows for all locations for this rt no
            var reportRows = (from r in db.RGReportRows.Where(r => r.RGReport.RTNo == rtNo).Include(rg => rg.RGReport).Include(f => f.FilmSize).Include(e => e.Energy).AsEnumerable()
                              group r by new { r.Location, r.Segment } into g
                              //latest row for each combination
                              let latest = g.Where(p => p.Remark != null)
                                             .OrderByDescending(p => p.RGReport.ReportDate)
                                             .FirstOrDefault() ??
                                           //just to handle a case where the remark hasn't been filled yet for this location-segment
                                           g.OrderByDescending(p => p.RGReport.ReportDate)
                                             .FirstOrDefault()
                              select latest).ToList();


            int slno = 1;
            foreach (var r in reportRows.Where(p => (filter == "False" || p.RemarkText != "ACCEPTABLE")).OrderBy(p => p.FPSLNo ?? 10000 + p.ID)) //for rows added, not present in FP Templates
            {
                var row = new FinalRTReportRow();
                r.CopyTo(row, string.Empty);
                //set parent id
                row.FinalRTReportID = finalReport.Id;
                //sl no should be independent
                row.SlNo = slno++;
                finalRows.Add(row);
            }

            //Added by Praveen to fix segment shuffling issue
            finalReport.FinalRTReportRows = finalRows;
            if (finalReport.StatusID == 2)
            {
                if (finalRows.SelectMany(p => p.Classifications).Count() > 0)
                    finalReport.Status.Status = "CASTING ACCEPTABLE AS PER LEVEL " + finalRows.SelectMany(p => p.Classifications.Split(',')).Where(m => !string.IsNullOrEmpty(m)).Select(int.Parse).Max();
                else
                    finalReport.Status.Status = "CASTING ACCEPTABLE AS PER LEVEL 1";
            }

            finalReport.ReportTypeNo = "C";
            return _mapper.Map<FinalRTReportViewModel>(finalReport);
        }

        #region address stickers
        public List<AddressStickerRowViewModel> GetAddressStickers(string reportNo, int cellNo, int RGReportID)
        {
            var rows = new List<RGReportRowViewModel>();
            for (var i = 1; i < cellNo; i++) rows.Add(null);

            var reportRows = db.RGReportRows.Where(p => p.RGReport.ID == RGReportID).Include(rg => rg.RGReport)
                .ThenInclude(f => f.FixedPattern).ThenInclude(c => c.Customer).Include(p => p.Energy).OrderBy(rg => rg.SlNo).ToList();

            rows.AddRange(_mapper.Map<List<RGReportRow>, List<RGReportRowViewModel>>(reportRows));

            //if not even, add something to the end to make it even
            if (rows.Count % 2 > 0) rows.Add(null);

            var addressStickerRows = new List<AddressStickerRowViewModel>();

            for (var i = 0; i < rows.Count / 2; i++)
            {
                addressStickerRows.Add(new AddressStickerRowViewModel
                {
                    AddressLabelCol1 = rows[i * 2],
                    AddressLabelCol2 = rows[i * 2 + 1]
                });
            }

            return addressStickerRows;
        }

        public List<DummyAddressStickerRowViewModel> GetDummyAddressStickers(string fixedPatternNo, int strCoverage, string rtNo, int cellNo)
        {
            var rows = new List<FPTemplateRowViewModel>();
            for (var i = 1; i < cellNo; i++) rows.Add(null);

            FixedPattern fixedPattern;
            Coverage coverage;
            FixedPatternTemplate fixedPatternTemplate = new FixedPatternTemplate();
            try
            {
                fixedPattern = db.FixedPatterns.Single(p => p.FPNo == fixedPatternNo);
                coverage = db.Coverages.Single(p => p.ID == strCoverage);
            }
            catch (InvalidOperationException e)
            {
                return null;
            }

            var fpTemplate = db.FixedPatternTemplates.Where(p => p.FixedPattern.FPNo == fixedPattern.FPNo &&
                                                                               p.Coverage.CoverageName == coverage.CoverageName)
                .Include(ft => ft.FPTemplateRows).ThenInclude(f => f.FilmSize).Include(fp => fp.FixedPattern).ThenInclude(c => c.Customer)
                .ThenInclude(fu => fu.Foundry).ThenInclude(p => p.Periods).FirstOrDefault();

            if (fpTemplate != null)
            {
                fixedPatternTemplate = fpTemplate;
            }
            else
            {
                //create a new fixed pattern template for this combination
                fpTemplate = new FixedPatternTemplate() { FixedPattern = fixedPattern, Coverage = coverage };
                db.FixedPatternTemplates.Add(fpTemplate);
                //save the fixed pattern template before sending it back, so that it has an ID
                db.SaveChanges();
                fixedPatternTemplate = fpTemplate;
            }

            var reportRows = fixedPatternTemplate.FPTemplateRows.OrderBy(rg => rg.SlNo).ToList();

            rows.AddRange(_mapper.Map<List<FPTemplateRow>, List<FPTemplateRowViewModel>>(reportRows));

            //if not even, add something to the end to make it even
            if (rows.Count % 3 > 0) rows.Add(null);

            var addressStickerRows = new List<DummyAddressStickerRowViewModel>();

            for (var i = 0; i < rows.Count / 3; i++)
            {
                addressStickerRows.Add(new DummyAddressStickerRowViewModel
                {
                    AddressLabelCol1 = rows[i * 3],
                    AddressLabelCol2 = rows[i * 3 + 1],
                    AddressLabelCol3 = rows[i * 3 + 2],
                    FPNo = fixedPattern.FPNo,
                    CoverageName = coverage.CoverageName,
                    RTNo = rtNo
                });
            }

            return addressStickerRows;
        }

        #endregion

        //Added by praveen to fix date issue that was causing.(Requirement:3rd july, 2014)
        protected RGReport UpdateReportDate(RGReport rgReport)
        {
            int reShootNo = rgReport.ReshootNo - 1;
            string rTNo = rgReport.RTNo;
            if (rgReport.ReshootNo > 0)
            {
                RGReport rgReportReshoot = db.RGReports.Where(p => p.ReshootNo == reShootNo && p.RTNo == rTNo).FirstOrDefault();

                if (rgReport != null && rgReportReshoot != null)
                {
                    if (rgReportReshoot.ReportDate.ToString("dd-MM-yyyy") == Convert.ToDateTime(rgReport.ReportDate).ToString("dd-MM-yyyy"))
                    {
                        rgReport.ReportDate = rgReportReshoot.ReportDate.AddMinutes(1);
                    }
                }
            }

            return rgReport;
        }
    }
}
