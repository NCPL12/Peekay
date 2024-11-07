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
    public class RGStatusRepository : IRGStatusRepository
    {
        private RadiographyContext db = new RadiographyContext();
        private readonly IMapper _mapper;
        public RGStatusRepository(IMapper mapper)
        {
            _mapper = mapper;
        }

        public void AddRGStatus(RGStatusViewModel rgStatusModel)
        {
            throw new NotImplementedException();
        }

        public void DeleteRGStatus(int id)
        {
            throw new NotImplementedException();
        }

        public List<RGStatusViewModel> GetAllRGStatuses()
        {
            try
            {
                return _mapper.Map<List<RGStatus>, List<RGStatusViewModel>>(db.RGStatuses.ToList());
            }
            catch (Exception)
            {
                throw;
            }
        }

        public RGStatusViewModel GetRGStatus(int id)
        {
            throw new NotImplementedException();
        }

        public bool RGStatusExists(int id)
        {
            throw new NotImplementedException();
        }

        public void UpdateRGStatus(RGStatusViewModel rgStatusModel)
        {
            throw new NotImplementedException();
        }
    }
}
