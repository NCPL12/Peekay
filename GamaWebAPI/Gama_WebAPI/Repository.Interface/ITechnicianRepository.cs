using Gama_WebAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gama_Model.ViewModel;

namespace Gama_WebAPI.Repository.Interface
{
    public interface ITechnicianRepository
    {
        List<TechnicianViewModel> GetAllTechnicians();
        TechnicianViewModel GetTechnician(int id);
        void UpdateTechnician(TechnicianViewModel technicianModel);
        void AddTechnician(TechnicianViewModel technicianModel);
        void DeleteTechnician(int id);
        bool TechnicianExists(int id);
    }
}
