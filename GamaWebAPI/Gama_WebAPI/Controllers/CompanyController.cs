using Gama_Model.ViewModel;
using Gama_Utilities.Utility;
using Gama_WebAPI.Repository.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Http.Description;

namespace Gama_WebAPI.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class CompanyController : ControllerBase
    {
        ICompanyRepository _companyRepository;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(CompanyController));

        public CompanyController(ICompanyRepository companyRepository)
        {
            _companyRepository = companyRepository;
        }

        [HttpGet]
        [Route("GetCompanies")]
        public IActionResult GetCompanies()
        {
            try
            {
                return Ok(_companyRepository.GetAllCompanies());
            }
            catch (Exception ex)
            {
                _logger.Error("CompanyController->GetCompanies-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpGet]
        [Route("GetRegisteredCompany")]
        public IActionResult GetRegisteredCompany()
        {
            try
            {
                return Ok(_companyRepository.GetRegisteredCompany());
            }
            catch (Exception ex)
            {
                _logger.Error("CompanyController->GetRegisteredCompany-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpPut("{id}")]        
        public IActionResult PutCompany(int id, CompanyViewModel companyModel)
        {
            try
            {
                foreach (var modelValue in ModelState.Values)
                {
                    modelValue.Errors.Clear();
                }
                _companyRepository.UpdateCompany(id, companyModel);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("CompanyController->PutCompany-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }
    }
}
