using Gama_Model.ViewModel;
using Gama_WebAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Repository.Interface
{
    public interface IDirectionRepository
    {
        List<DirectionViewModel> GetAllDirections();
        DirectionViewModel GetDirection(int id);
        void UpdateDirection(DirectionViewModel directionModel);
        void AddDirection(DirectionViewModel directionModel);
        void DeleteDirection(int id);
        bool DirectionExists(int id);
        bool DirectionValueExists(DirectionViewModel directionModel);
    }
}
