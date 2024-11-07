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
    public class DirectionRepository : IDirectionRepository
    {
        private RadiographyContext db = new RadiographyContext();
        private readonly IMapper _mapper;

        public DirectionRepository(IMapper mapper)
        {
            _mapper = mapper;
        }
        public void AddDirection(DirectionViewModel directionModel)
        {
            throw new NotImplementedException();
        }

        public void DeleteDirection(int id)
        {
            throw new NotImplementedException();
        }

        public bool DirectionExists(int id)
        {
            throw new NotImplementedException();
        }

        public bool DirectionValueExists(DirectionViewModel directionModel)
        {
            throw new NotImplementedException();
        }

        public List<DirectionViewModel> GetAllDirections()
        {
            try
            {
                return _mapper.Map<List<Direction>, List<DirectionViewModel>>(db.Directions.ToList());
            }
            catch (Exception)
            {
                throw;
            }
        }

        public DirectionViewModel GetDirection(int id)
        {
            throw new NotImplementedException();
        }

        public void UpdateDirection(DirectionViewModel directionModel)
        {
            throw new NotImplementedException();
        }
    }
}
