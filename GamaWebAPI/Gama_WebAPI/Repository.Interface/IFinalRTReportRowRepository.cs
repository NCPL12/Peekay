using Gama_WebAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Repository.Interface
{
    public interface IFinalRTReportRowRepository
    {
        List<FinalRTReportRow> GetAllFinalRTReportRows();
        FinalRTReportRow GetFinalRTReportRow(int id);
        void UpdateFinalRTReportRow(int id, FinalRTReportRow FinalRTReportRowModel);
        void AddFinalRTReportRow(FinalRTReportRow FinalRTReportRowModel);
        void DeleteFinalRTReportRow(int id);
        bool FinalRTReportRowExists(int id);
    }
}
