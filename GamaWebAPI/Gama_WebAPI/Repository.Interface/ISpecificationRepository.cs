using Gama_Model.ViewModel;
using Gama_WebAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Repository.Interface
{
    public interface ISpecificationRepository
    {
        List<SpecificationViewModel> GetAllSpecifications();
        SpecificationViewModel GetSpecification(int id);
        void UpdateSpecification(SpecificationViewModel specificationModel);
        void AddSpecification(SpecificationViewModel specificationModel);
        void DeleteSpecification(int id);
        bool SpecificationExists(int id);
    }
}
