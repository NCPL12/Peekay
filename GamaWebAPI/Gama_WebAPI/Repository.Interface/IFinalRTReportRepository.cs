using Gama_WebAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Repository.Interface
{
    public interface IFinalRTReportRepository
    {
        List<FinalRTReport> GetAllFinalRTReports();
        FinalRTReport GetFinalRTReport(int id);
        void UpdateFinalRTReport(int id, FinalRTReport finalRTReportModel);
        void AddFinalRTReport(FinalRTReport finalRTReportModel);
        void DeleteFinalRTReport(int id);
        bool FinalRTReportExists(int id);
    }
}
