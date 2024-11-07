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
    public class FoundryController : ControllerBase
    {
        IFoundryRepository _foundryRepository;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(FoundryController));

        public FoundryController(IFoundryRepository foundryRepository)
        {
            _foundryRepository = foundryRepository;
        }

        [HttpGet]
        [Route("GetAllFoundries")]
        public IActionResult GetAllFoundries()
        {
            try
            {
                return Ok(_foundryRepository.GetAllFoundries());
            }
            catch (Exception ex)
            {
                _logger.Error("FoundryController->GetAllFoundries-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpPut]
        public IActionResult UpdateFoundry(FoundryViewModel foundryViewModel)
        {
            try
            {
                _foundryRepository.UpdateFoundry(foundryViewModel);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("FoundryController->UpdateFoundry-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpPost]
        public IActionResult AddFoundry(FoundryViewModel foundryViewModel)
        {
            try
            {
                _foundryRepository.AddFoundry(foundryViewModel);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("FoundryController->AddFoundry-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpDelete]
        public IActionResult DeleteFoundry(int foundryId)
        {
            try
            {
                _foundryRepository.DeleteFoundry(foundryId);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("FoundryController->DeleteFoundry-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }
    }
}
