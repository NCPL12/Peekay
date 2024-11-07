using Gama_Model.ViewModel;
using Gama_WebAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Repository.Interface
{
    public interface IThicknessRangeForEnergyRepository
    {
        List<ThicknessRangeForEnergyViewModel> GetAllThicknessRangeForEnergies();
        ThicknessRangeForEnergyViewModel GetThicknessRangeForEnergy(int id);
        void UpdateThicknessRangeForEnergy(ThicknessRangeForEnergyViewModel thicknessRangeForEnergyModel);
        void AddThicknessRangeForEnergy(ThicknessRangeForEnergyViewModel thicknessRangeForEnergyModel);
        void DeleteThicknessRangeForEnergy(int id);
        bool ThicknessRangeForEnergyExists(int id);
    }
}
