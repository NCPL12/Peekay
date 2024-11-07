using Gama_Model.ViewModel;
using Gama_WebAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Repository.Interface
{
    public interface IFilmConsumptionReportRowRepository
    {
        List<FilmConsumptionReportRowViewModel> GetAllFilmConsumptionReportRows();
        FilmConsumptionReportRowViewModel GetFilmConsumptionReportRow(int id);
        IEnumerable<FilmConsumptionReportRowViewModel> GetFilmConsumptionReport(int foundryId, DateTime fromDate, DateTime toDate);
        IEnumerable<FilmConsumptionReportRowViewModel> GetCastingHandledReport(int foundryId, DateTime fromDate, DateTime toDate);
        IEnumerable<FilmConsumptionReportRowViewModel> GetCastingHistoryReport(int foundryId, string RTNo, string HeatNo, string fpNo, int? coverageId);

        List<RGReportViewModel> GetRGReportsOnRtNoAndReshootNoForReport(String RtNo, int ReshootNo);
    }
}
