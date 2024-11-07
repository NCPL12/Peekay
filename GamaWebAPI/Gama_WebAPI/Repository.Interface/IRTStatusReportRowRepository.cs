using Gama_Model.ViewModel;
using Gama_WebAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Repository.Interface
{
    public interface IRTStatusReportRowRepository
    {
        IEnumerable<RTStatusReportRowViewModel> GetAllRTStatusReportRows(int foundryId, DateTime? fromDate, DateTime? toDate, string RTNo, string HeatNo, string fpNo, int? coverageId);        
    }
}
