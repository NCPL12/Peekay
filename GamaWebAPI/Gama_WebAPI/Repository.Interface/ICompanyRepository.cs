using Gama_Model.ViewModel;
using Gama_WebAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Repository.Interface
{
    public interface ICompanyRepository
    {
        List<CompanyViewModel> GetAllCompanies();
        CompanyViewModel GetCompany(int id);
        CompanyViewModel GetRegisteredCompany();
        void UpdateCompany(int id, CompanyViewModel companyModel);
        void AddCompany(CompanyViewModel companyModel);
        void DeleteCompany(int id);
        bool CompanyExists(int id);
        bool CompanyNameExists(CompanyViewModel companyModel);
    }
}
