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
    public class SpecificationController : ControllerBase
    {
        ISpecificationRepository _specificationRepository;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(SpecificationController));

        public SpecificationController(ISpecificationRepository specificationRepository)
        {
            _specificationRepository = specificationRepository;
        }

        [HttpGet]
        [Route("GetAllSpecifications")]
        public IActionResult GetAllSpecifications()
        {
            try
            {
                return Ok(_specificationRepository.GetAllSpecifications());
            }
            catch (Exception ex)
            {
                _logger.Error("SpecificationController->GetAllSpecifications-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpPut]
        public IActionResult UpdateSpecification(SpecificationViewModel specificationViewModel)
        {
            try
            {
                _specificationRepository.UpdateSpecification(specificationViewModel);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("SpecificationController->UpdateSpecification-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpPost]
        public IActionResult AddSpecification(SpecificationViewModel specificationViewModel)
        {
            try
            {
                _specificationRepository.AddSpecification(specificationViewModel);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("SpecificationController->AddSpecification-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpDelete]
        public IActionResult DeleteSpecification(int specificationId)
        {
            try
            {
                _specificationRepository.DeleteSpecification(specificationId);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("SpecificationController->DeleteSpecification-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }
    }
}
