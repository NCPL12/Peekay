using Gama_WebAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Repository.Interface
{
    public interface IDefectRepository
    {
        List<Defect> GetAllDefects();
        Defect GetDefect(int id);
        void UpdateDefect(int id, Defect defectModel);
        void AddDefect(Defect defectModel);
        void DeleteDefect(int id);
        bool DefectExists(int id);
        bool DefectNameExists(Defect defectModel);
    }
}
