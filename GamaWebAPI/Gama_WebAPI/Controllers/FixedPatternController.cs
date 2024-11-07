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
    public class FixedPatternController : ControllerBase
    {
        IFixedPatternRepository _fixedPatternRepository;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(FixedPatternController));

        public FixedPatternController(IFixedPatternRepository fixedPatternRepository)
        {
            _fixedPatternRepository = fixedPatternRepository;
        }

        [HttpGet]
        [Route("GetAllFixedPatterns")]
        public IActionResult GetAllFixedPatterns(Guid userId)
        {
            try
            {
                return Ok(_fixedPatternRepository.GetAllFixedPatterns(userId));
            }
            catch (Exception ex)
            {
                _logger.Error("FixedPatternController->GetAllFixedPatterns-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpPut]
        public IActionResult UpdateFixedPattern(FixedPatternViewModel fixedPatternViewModel)
        {
            try
            {
                _fixedPatternRepository.UpdateFixedPattern(fixedPatternViewModel);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("FixedPatternController->UpdateFixedPattern-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpPost]
        public IActionResult AddFixedPattern(FixedPatternViewModel fixedPatternViewModel)
        {
            try
            {
                _fixedPatternRepository.AddFixedPattern(fixedPatternViewModel);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("FixedPatternController->AddFixedPattern-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpDelete]
        public IActionResult DeleteFixedPattern(int fixedPatternId)
        {
            try
            {                
                return Ok(_fixedPatternRepository.DeleteFixedPattern(fixedPatternId));
            }
            catch (Exception ex)
            {
                _logger.Error("FixedPatternController->DeleteFixedPattern-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpGet]
        [Route("FixedPatternExists")]        
        public IActionResult FixedPatternExists(int fixedPatternId, string fpNo)
        {
            try
            {
                bool fixedPatternExists = _fixedPatternRepository.FixedPatternExists(fixedPatternId, fpNo);
                return Ok(fixedPatternExists);
            }
            catch (Exception ex)
            {
                _logger.Error("FixedPatternController->FixedPatternExists-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }
    }
}
