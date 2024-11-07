using Gama_WebAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Repository.Interface
{
    public interface ILocationClassRepository
    {
        List<LocationClass> GetAllLocationClasses();
        LocationClass GetLocationClass(int id);
    }
}
