using Gama_Model.ViewModel;
using Gama_WebAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Repository.Interface
{
    public interface IEnergyRepository
    {
        List<EnergyViewModel> GetAllEnergies();
        EnergyViewModel GetEnergy(int id);
        void UpdateEnergy(EnergyViewModel energyModel);
        void AddEnergy(EnergyViewModel energyModel);
        void DeleteEnergy(int id);
        bool EnergyExists(int id);
        bool EnergyValueExists(EnergyViewModel energyModel);
    }
}
