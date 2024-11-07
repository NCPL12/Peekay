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
    public class CompanyRepository : ICompanyRepository
    {
        private RadiographyContext db = new RadiographyContext();
        private readonly IMapper _mapper;

        public CompanyRepository(IMapper mapper)
        {
            _mapper = mapper;
        }

        public void AddCompany(CompanyViewModel companyModel)
        {
            throw new NotImplementedException();
        }

        public bool CompanyExists(int id)
        {
            throw new NotImplementedException();
        }

        public bool CompanyNameExists(CompanyViewModel companyModel)
        {
            throw new NotImplementedException();
        }

        public void DeleteCompany(int id)
        {
            throw new NotImplementedException();
        }

        public List<CompanyViewModel> GetAllCompanies()
        {
            try
            {
                List<CompanyViewModel> companyModelList = new List<CompanyViewModel>();

                foreach (Company company in db.Companies.OrderBy(c => c.Name))
                {
                    CompanyViewModel companyModel = _mapper.Map<CompanyViewModel>(company);
                    companyModelList.Add(companyModel);
                }
                return companyModelList;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public CompanyViewModel GetCompany(int id)
        {
            try
            {
                Company company = db.Companies.Find(id);
                CompanyViewModel companyModel = _mapper.Map<CompanyViewModel>(company);
                return companyModel;
            }
            catch (Exception)
            {

                throw;
            }
        }

        public CompanyViewModel GetRegisteredCompany()
        {
            try
            {
                Company company = db.Companies.First();
                CompanyViewModel companyModel = _mapper.Map<CompanyViewModel>(company);
                return companyModel;
            }
            catch (Exception)
            {

                throw;
            }
        }

        public void UpdateCompany(int id, CompanyViewModel companyModel)
        {
            Company company = _mapper.Map<Company>(companyModel);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.Entry(company).State = EntityState.Modified;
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
    }
}
