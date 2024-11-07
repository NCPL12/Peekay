using Gama_Model.ViewModel;
using Gama_WebAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Repository.Interface
{
    public interface IRGReportRepository
    {
        List<RGReportViewModel> GetAllRGReports();
        RGReportViewModel GetRGReport(int id);
        void UpdateRGReport(RGReportViewModel rgReportModel);
        void AddRGReport(RGReportViewModel rgReportModel);
        void DeleteRGReport(int id);
        bool RGReportExists(int id);
        IEnumerable<RGReportViewModel> GetRGReportsByDate(int foundryId, DateTime? fromDate, DateTime? toDate, string rtNo, string heatNo, int? coverageId, Guid userId);
        List<TechniqueViewModel> GetAllTechniques();
        RGReportViewModel GetNewRGReport(string strFPNo, string strCoverage, string rtNo, bool isDirectlyReshoot, Guid userId);
        IEnumerable<string> GetEndCustomerNames(Guid userId);
        FinalRTReportViewModel GetFinalRTReport(string rtNo, string filter = "False");
        List<DummyAddressStickerRowViewModel> GetDummyAddressStickers(string fixedPatternNo, int strCoverage, string rtNo, int cellNo);
        List<AddressStickerRowViewModel> GetAddressStickers(string reportNo, int cellNo, int RGReportID);
    }
}
