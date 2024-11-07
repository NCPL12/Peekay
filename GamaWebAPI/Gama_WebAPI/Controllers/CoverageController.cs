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
    public class CoverageController : ControllerBase
    {
        ICoverageRepository _coverageRepository;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(CoverageController));

        public CoverageController(ICoverageRepository coverageRepository)
        {
            _coverageRepository = coverageRepository;
        }

        [HttpGet]
        [Route("GetAllCoverages")]
        public IActionResult GetAllCoverages()
        {
            try
            {
                return Ok(_coverageRepository.GetAllCoverages());
            }
            catch (Exception ex)
            {
                _logger.Error("CoverageController->GetAllCoverages-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpPut]
        public async Task<IActionResult> UpdateCoverage(CoverageViewModel coverageViewModel)
        {
            try
            {
                await _coverageRepository.UpdateCoverage(coverageViewModel);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("CoverageController->UpdateCoverage-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpPost]
        public IActionResult AddCoverage(CoverageViewModel coverageViewModel)
        {
            try
            {
                _coverageRepository.AddCoverage(coverageViewModel);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("CoverageController->AddCoverage-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteCoverage(int coverageId)
        {
            try
            {
                await _coverageRepository.DeleteCoverage(coverageId);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("CoverageController->DeleteCoverage-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }
    }
}
