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
    public class CastingHandledReportController : ControllerBase
    {
        IFilmConsumptionReportRowRepository _filmConsumptionReportRowRepository;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(CastingHandledReportController));

        public CastingHandledReportController(IFilmConsumptionReportRowRepository filmConsumptionReportRowRepository)
        {
            _filmConsumptionReportRowRepository = filmConsumptionReportRowRepository;
        }

        [HttpGet]
        [Route("GetCastingHandledReport")]
        public IActionResult GetCastingHandledReport(int foundryId, DateTime fromDate, DateTime toDate)
        {
            try
            {
                return Ok(_filmConsumptionReportRowRepository.GetCastingHandledReport(foundryId, fromDate, toDate));
            }
            catch (Exception ex)
            {
                _logger.Error("CastingHandledReportController->GetCastingHandledReport-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpGet]
        [Route("GetRGReportsOnRtNoAndReshootNoForReport")]
        public IActionResult GetRGReportsOnRtNoAndReshootNoForReport(String rtNo, int reshootNo)
        {
            try
            {
                return Ok(_filmConsumptionReportRowRepository.GetRGReportsOnRtNoAndReshootNoForReport(rtNo, reshootNo));
            }
            catch (Exception ex)
            {
                _logger.Error("CastingHandledReportController->GetRGReportsOnRtNoAndReshootNoForReport-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }
    }
}
