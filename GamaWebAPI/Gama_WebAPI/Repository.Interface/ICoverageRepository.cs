using Gama_Model.ViewModel;
using Gama_WebAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Repository.Interface
{
    public interface ICoverageRepository
    {
        List<CoverageViewModel> GetAllCoverages();
        CoverageViewModel GetCoverage(int id);
        Task UpdateCoverage(CoverageViewModel coverageModel);
        void AddCoverage(CoverageViewModel coverageModel);
        Task DeleteCoverage(int id);
        bool CoverageExists(int id);
        bool CoverageNameExists(CoverageViewModel coverageModel);
    }
}
