using Gama_Model.ViewModel;
using Gama_WebAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Repository.Interface
{
    public interface IRGReportRowTypeRepository
    {
        List<RGReportRowTypeViewModel> GetAllRGReportRowTypes();
        RGReportRowTypeViewModel GetRGReportRowType(int id);
        void UpdateRGReportRowType(int id, RGReportRowTypeViewModel rgReportRowTypeModel);
        void AddRGReportRowType(RGReportRowTypeViewModel rgReportRowTypeModel);
        void DeleteRGReportRowType(int id);
        bool RGReportRowTypeExists(int id);
    }
}
