using Gama_Model.ViewModel;
using Gama_WebAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Repository.Interface
{
    public interface IFixedPatternRepository
    {
        List<FixedPatternViewModel> GetAllFixedPatterns(Guid userId);
        FixedPatternViewModel GetFixedPattern(int id);
        void UpdateFixedPattern(FixedPatternViewModel FixedPatternModel);
        void AddFixedPattern(FixedPatternViewModel FixedPatternModel);
        bool DeleteFixedPattern(int id);
        bool FixedPatternExists(int id, string fpNo);
    }
}
