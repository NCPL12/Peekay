using Gama_Model.ViewModel;
using Gama_WebAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Repository.Interface
{
    public interface IFixedPatternTemplateRepository
    {
        List<FixedPatternTemplateViewModel> GetAllFixedPatternTemplates(int fixedPatternID);
        FixedPatternTemplateViewModel GetFixedPatternTemplate(int id);
        List<FPTemplateRowViewModel> UpdateFixedPatternTemplate(FixedPatternTemplateViewModel fixedPatternTemplateModel);
        void AddFixedPatternTemplate(FixedPatternTemplateViewModel fixedPatternTemplateModel);
        void DeleteFixedPatternTemplate(int id);
        bool FixedPatternTemplateExists(int id);
        List<FPTemplateRowViewModel> GetFPTemplateRowsForCoverage(int fixedPatternID, int coverageID);
    }
}
