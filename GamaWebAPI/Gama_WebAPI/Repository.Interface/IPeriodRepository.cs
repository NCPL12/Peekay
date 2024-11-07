using Gama_WebAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Repository.Interface
{
    public interface IPeriodRepository
    {
        List<Period> GetAllPeriods();
        Period GetPeriod(int id);
        void UpdatePeriod(int id, Period periodModel);
        void AddPeriod(Period periodModel);
        void DeletePeriod(int id);
        bool PeriodExists(int id);
    }
}
