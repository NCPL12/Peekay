using Gama_WebAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Repository.Interface
{
    public interface IRGReportRowRepository
    {
        List<RGReportRow> GetAllRGReportRows();
        RGReportRow GetRGReportRow(int id);
        void UpdateRGReportRow(int id, RGReportRow rgReportRowModel);
        void AddRGReportRow(RGReportRow rgReportRowModel);
        void DeleteRGReportRow(int id);
        bool RGReportRowExists(int id);
    }
}
