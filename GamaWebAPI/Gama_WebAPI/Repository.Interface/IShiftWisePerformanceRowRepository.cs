using Gama_Model.ViewModel;
using Gama_WebAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Repository.Interface
{
    public interface IShiftWisePerformanceRowRepository
    {
        IEnumerable<ShiftWisePerformanceRowViewModel> GetShiftWisePerformanceReport(DateTime fromDate, DateTime toDate, int technicianId = -1);        
    }
}
