using Gama_Model.ViewModel;
using Gama_WebAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Repository.Interface
{
    public interface IRGStatusRepository
    {
        List<RGStatusViewModel> GetAllRGStatuses();
        RGStatusViewModel GetRGStatus(int id);
        void UpdateRGStatus(RGStatusViewModel rgStatusModel);
        void AddRGStatus(RGStatusViewModel rgStatusModel);
        void DeleteRGStatus(int id);
        bool RGStatusExists(int id);
    }
}
