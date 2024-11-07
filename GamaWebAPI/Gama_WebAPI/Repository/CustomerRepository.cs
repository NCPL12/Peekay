using AutoMapper;
using Gama_Model.ViewModel;
using Gama_WebAPI.Models;
using Gama_WebAPI.Repository.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Repository
{
    public class CustomerRepository : ICustomerRepository
    {
        private RadiographyContext db = new RadiographyContext();
        private readonly IMapper _mapper;
        public CustomerRepository(IMapper mapper)
        {
            _mapper = mapper;
        }
        public void AddCustomer(CustomerViewModel customerModel)
        {
            Customer customer = _mapper.Map<Customer>(customerModel);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.Customers.Add(customer);
                    db.SaveChanges();

                    dbContextTransaction.Commit();
                }
                catch (Exception ex)
                {
                    dbContextTransaction.Rollback();
                    throw;
                }
            }
        }

        public bool CustomerExists(int id)
        {
            throw new NotImplementedException();
        }

        public bool CustomerNameExists(CustomerViewModel customerModel)
        {
            throw new NotImplementedException();
        }

        public void DeleteCustomer(int id)
        {
            Customer customer = db.Customers.Find(id);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.Customers.Remove(customer);
                    db.SaveChanges();

                    dbContextTransaction.Commit();
                }
                catch (Exception ex)
                {
                    dbContextTransaction.Rollback();
                    throw;
                }
            }
        }

        public List<CustomerViewModel> GetAllCustomers(Guid userId)
        {
            try
            {
                #region # Get foundry ID for logged In user
                UserManagerRepository userManagerRepository = new UserManagerRepository(_mapper);
                UserViewModel user = userManagerRepository.GetUser(userId);
                var foundryID = userManagerRepository.GetFoundryIDForUser(user);
                #endregion

                List<CustomerViewModel> customers = new List<CustomerViewModel>();
                foreach (Customer customer in db.Customers.Where(p => p.FoundryID == (foundryID ?? p.FoundryID)).Include(m => m.Foundry))
                {
                    CustomerViewModel customerViewModel = _mapper.Map<CustomerViewModel>(customer);
                    customerViewModel.FoundryName = customer.Foundry.FoundryName;
                    customers.Add(customerViewModel);
                }
                return customers;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public CustomerViewModel GetCustomer(int id)
        {
            throw new NotImplementedException();
        }

        public void UpdateCustomer(CustomerViewModel customerModel)
        {
            Customer customer = _mapper.Map<Customer>(customerModel);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.Entry(customer).State = EntityState.Modified;
                    db.SaveChanges();
                    dbContextTransaction.Commit();

                }
                catch (Exception)
                {
                    dbContextTransaction.Rollback();
                    throw;
                }
            }
        }

        public List<CustomerViewModel> GetAllCustomersByFoundry(int foundryId)
        {
            try
            {
                List<CustomerViewModel> customers = new List<CustomerViewModel>();
                foreach (Customer customer in db.Customers.Where(m => m.FoundryID == foundryId).Include(m => m.Foundry))
                {
                    CustomerViewModel customerViewModel = _mapper.Map<CustomerViewModel>(customer);
                    customerViewModel.FoundryName = customer.Foundry.FoundryName;
                    customers.Add(customerViewModel);
                }
                return customers;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
