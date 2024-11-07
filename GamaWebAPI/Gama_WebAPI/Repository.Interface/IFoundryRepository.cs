using Gama_Model.ViewModel;
using Gama_WebAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Repository.Interface
{
    public interface IFoundryRepository
    {
        List<FoundryViewModel> GetAllFoundries();
        FoundryViewModel GetFoundry(int id);
        void UpdateFoundry(FoundryViewModel foundryViewModel);
        void AddFoundry(FoundryViewModel foundryViewModel);
        void DeleteFoundry(int id);
        bool FoundryExists(int id);
    }
}
