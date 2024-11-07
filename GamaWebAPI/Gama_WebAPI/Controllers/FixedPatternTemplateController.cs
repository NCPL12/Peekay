using Gama_Model.ViewModel;
using Gama_Utilities.Utility;
using Gama_WebAPI.Repository.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class FixedPatternTemplateController : ControllerBase
    {
        IFixedPatternTemplateRepository _fixedPatternTemplateRepository;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(FixedPatternTemplateController));

        public FixedPatternTemplateController(IFixedPatternTemplateRepository fixedPatternTemplateRepository)
        {
            _fixedPatternTemplateRepository = fixedPatternTemplateRepository;
        }

        [HttpGet]
        [Route("GetAllFixedPatternTemplates")]
        public IActionResult GetAllFixedPatternTemplates(int fixedPatternId)
        {
            try
            {
                return Ok(_fixedPatternTemplateRepository.GetAllFixedPatternTemplates(fixedPatternId));
            }
            catch (Exception ex)
            {
                _logger.Error("FixedPatternTemplateController->GetAllFixedPatternTemplates-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpPut]
        public IActionResult UpdateFixedPatternTemplate(FixedPatternTemplateViewModel fixedPatternTemplateViewModel)
        {
            try
            {
                return Ok(_fixedPatternTemplateRepository.UpdateFixedPatternTemplate(fixedPatternTemplateViewModel));                
            }
            catch (Exception ex)
            {
                _logger.Error("FixedPatternTemplateController->UpdateFixedPatternTemplate-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpPost]
        public IActionResult AddFixedPatternTemplate(FixedPatternTemplateViewModel fixedPatternTemplateViewModel)
        {
            try
            {
                _fixedPatternTemplateRepository.AddFixedPatternTemplate(fixedPatternTemplateViewModel);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("FixedPatternTemplateController->AddFixedPatternTemplate-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpDelete]
        public IActionResult DeleteFixedPatternTemplate(int fixedPatternTemplateId)
        {
            try
            {
                _fixedPatternTemplateRepository.DeleteFixedPatternTemplate(fixedPatternTemplateId);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("FixedPatternTemplateController->DeleteFixedPatternTemplate-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpGet]
        [Route("GetFPTemplateRowsForCoverage")]
        public IActionResult GetFPTemplateRowsForCoverage(int fixedPatternId, int coverageId)
        {
            try
            {
                return Ok(_fixedPatternTemplateRepository.GetFPTemplateRowsForCoverage(fixedPatternId, coverageId));
            }
            catch (Exception ex)
            {
                _logger.Error("FixedPatternTemplateController->GetFPTemplateRowsForCoverage-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }
    }
}
