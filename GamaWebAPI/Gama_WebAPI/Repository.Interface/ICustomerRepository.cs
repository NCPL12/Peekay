using Gama_Model.ViewModel;
using Gama_WebAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Repository.Interface
{
    public interface ICustomerRepository
    {
        List<CustomerViewModel> GetAllCustomers(Guid userId);
        CustomerViewModel GetCustomer(int id);
        void UpdateCustomer(CustomerViewModel customerModel);
        void AddCustomer(CustomerViewModel customerModel);
        void DeleteCustomer(int id);
        bool CustomerExists(int id);
        bool CustomerNameExists(CustomerViewModel customerModel);
        List<CustomerViewModel> GetAllCustomersByFoundry(int foundryId);
    }
}
