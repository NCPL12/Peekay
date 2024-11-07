using Gama_Model.ViewModel;
using Gama_WebAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Repository.Interface
{
    public interface IShiftRepository
    {
        List<ShiftViewModel> GetAllShifts();
        ShiftViewModel GetShift(int id);
        void UpdateShift(int id, ShiftViewModel shiftModel);
        void AddShift(ShiftViewModel shiftModel);
        void DeleteShift(int id);
        bool ShiftExists(int id);
    }
}
