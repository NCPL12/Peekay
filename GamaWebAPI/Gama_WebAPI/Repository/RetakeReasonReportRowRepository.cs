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
    public class RetakeReasonReportRowRepository : IRetakeReasonReportRowRepository
    {
        private RadiographyContext db = new RadiographyContext();
        private readonly IMapper _mapper;

        public RetakeReasonReportRowRepository(IMapper mapper)
        {
            _mapper = mapper;
        }

        public List<RetakeReasonReportRowViewModel> GetAllRetakeReasonReportRows()
        {
            try
            {
                return _mapper.Map<List<RetakeReasonReportRow>, List<RetakeReasonReportRowViewModel>>(db.RetakeReasonReportRows.ToList());
            }
            catch (Exception)
            {
                throw;
            }
        }

        public RetakeReasonReportRowViewModel GetRetakeReasonReportRow(int id)
        {
            try
            {
                RetakeReasonReportRow retakeReasonReportRow = db.RetakeReasonReportRows.Find(id);
                RetakeReasonReportRowViewModel retakeReasonReportRowViewModel = _mapper.Map<RetakeReasonReportRowViewModel>(retakeReasonReportRow);
                return retakeReasonReportRowViewModel;
            }
            catch (Exception)
            {

                throw;
            }
        }

        public IEnumerable<RetakeReasonReportRowViewModel> GetAllRetakeReasonReportRows(int foundryId, DateTime? fromDate, DateTime? toDate, int? retakeReasonID, Guid userId)
        {
            try
            {
                #region # Get foundry ID for logged In user
                UserManagerRepository userManagerRepository = new UserManagerRepository(_mapper);
                UserViewModel user = userManagerRepository.GetUser(userId);
                #endregion

                //from date and to date to not consider time
                if (fromDate != default(DateTime))
                    fromDate = ((DateTime)fromDate).Date;
                else
                    fromDate = null;

                if (toDate != default(DateTime))
                    toDate = ((DateTime)toDate).Date.AddDays(1);
                else
                    toDate = null;

                var intermediate = (from rg in db.RGReportRows
                                    join r in db.RGReports on rg.RGReportID equals r.ID
                                    join rr in db.RetakeReasons on rg.RetakeReasonID equals rr.ID
                                    let rowFId = r.FixedPattern.Customer.FoundryID
                                    where rowFId == (foundryId == -1 ? rowFId : foundryId)
                                    && (fromDate == null || r.ReportDate >= fromDate)
                                    && (toDate == null || r.ReportDate < toDate)
                                    && ((retakeReasonID == null || retakeReasonID == -1) || (rg.RetakeReasonID == retakeReasonID))
                                    select new
                                    {
                                        ID = Guid.NewGuid(),
                                        FPNo = r.FixedPattern.FPNo,
                                        Coverage = r.Coverage.CoverageName,
                                        RTNo = r.RTNo,
                                        Location = rg.Location,
                                        Segment = rg.Segment,
                                        RetakeReason = rr.Value,
                                        ReportNo = r.ReportNo,
                                        ReportDate = r.ReportDate,
                                        DateOfTest = r.DateOfTest,
                                        TechnicianID = rg.TechnicianID,
                                        UserName = user.UserName
                                    }).ToList();


                return from r in intermediate
                       select new RetakeReasonReportRowViewModel
                       {
                           ID = r.ID,
                           FPNo = r.FPNo,
                           Coverage = r.Coverage,
                           RTNo = r.RTNo,
                           Location = r.Location,
                           Segment = r.Segment,
                           RetakeReason = r.RetakeReason,
                           ReportNo = r.ReportNo,
                           ReportDate = r.ReportDate,
                           DateOfTest = r.DateOfTest,
                           TechnicianID = r.TechnicianID,
                           UserName = r.UserName
                       };
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
