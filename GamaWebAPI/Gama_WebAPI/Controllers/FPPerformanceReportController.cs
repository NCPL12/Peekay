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
    public class FPPerformanceReportController : ControllerBase
    {
        IFixedPatternPerformanceRowRepository _fixedPatternPerformanceRowRepository;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(FPPerformanceReportController));

        public FPPerformanceReportController(IFixedPatternPerformanceRowRepository fixedPatternPerformanceRowRepository)
        {
            _fixedPatternPerformanceRowRepository = fixedPatternPerformanceRowRepository;
        }

        [HttpGet]
        [Route("GetFixedPatternPerformanceReport")]
        public IActionResult GetFixedPatternPerformanceReport(string fpNo, bool like, Guid userId)
        {
            try
            {
                return Ok(_fixedPatternPerformanceRowRepository.GetFixedPatternPerformanceReport(fpNo, like, userId));
            }
            catch (Exception ex)
            {
                _logger.Error("FPPerformanceReportController->GetFixedPatternPerformanceReport-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }
    }
}
