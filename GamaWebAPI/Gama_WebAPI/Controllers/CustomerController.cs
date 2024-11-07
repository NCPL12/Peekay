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

namespace Gama_WebAPI.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        ICustomerRepository _customerRepository;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(CustomerController));

        public CustomerController(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        [HttpGet]
        [Route("GetAllCustomers")]
        public IActionResult GetAllCustomers(Guid userId)
        {
            try
            {
                return Ok(_customerRepository.GetAllCustomers(userId));
            }
            catch (Exception ex)
            {
                _logger.Error("CustomerController->GetAllCustomers-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpPut]
        public IActionResult UpdateCustomer(CustomerViewModel customerViewModel)
        {
            try
            {
                _customerRepository.UpdateCustomer(customerViewModel);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("CustomerController->UpdateCustomer-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpPost]
        public IActionResult AddCustomer(CustomerViewModel customerViewModel)
        {
            try
            {
                _customerRepository.AddCustomer(customerViewModel);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("CustomerController->AddCustomer-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpDelete]
        public IActionResult DeleteCustomer(int customerId)
        {
            try
            {
                _customerRepository.DeleteCustomer(customerId);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("CustomerController->DeleteCustomer-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpGet]
        [Route("GetAllCustomersByFoundry")]
        public IActionResult GetAllCustomersByFoundry(int foundryId)
        {
            try
            {
                return Ok(_customerRepository.GetAllCustomersByFoundry(foundryId));
            }
            catch (Exception ex)
            {
                _logger.Error("CustomerController->GetAllCustomersByFoundry-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }
    }
}
