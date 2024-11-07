using AutoMapper;
using Gama_Model.ViewModel;
using Gama_WebAPI.Models;
using Gama_WebAPI.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Repository
{
    public class ShiftRepository : IShiftRepository
    {
        private RadiographyContext db = new RadiographyContext();
        private readonly IMapper _mapper;
        public ShiftRepository(IMapper mapper)
        {
            _mapper = mapper;
        }

        public void AddShift(ShiftViewModel shiftModel)
        {
            throw new NotImplementedException();
        }

        public void DeleteShift(int id)
        {
            throw new NotImplementedException();
        }

        public List<ShiftViewModel> GetAllShifts()
        {
            try
            {
                return _mapper.Map<List<Shift>, List<ShiftViewModel>>(db.Shifts.ToList());
            }
            catch (Exception)
            {
                throw;
            }
        }

        public ShiftViewModel GetShift(int id)
        {
            throw new NotImplementedException();
        }

        public bool ShiftExists(int id)
        {
            throw new NotImplementedException();
        }

        public void UpdateShift(int id, ShiftViewModel shiftModel)
        {
            throw new NotImplementedException();
        }
    }
}
