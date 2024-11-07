using Gama_Model.ViewModel;
using Gama_WebAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Repository.Interface
{
    public interface IRetakeReasonReportRowRepository
    {
        List<RetakeReasonReportRowViewModel> GetAllRetakeReasonReportRows();
        RetakeReasonReportRowViewModel GetRetakeReasonReportRow(int id);
        IEnumerable<RetakeReasonReportRowViewModel> GetAllRetakeReasonReportRows(int foundryId, DateTime? fromDate, DateTime? toDate, int? retakeReasonID, Guid userId);
    }
}
