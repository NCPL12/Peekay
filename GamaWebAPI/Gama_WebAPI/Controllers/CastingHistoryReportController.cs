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
    public class CastingHistoryReportController : ControllerBase
    {
        IFilmConsumptionReportRowRepository _filmConsumptionReportRowRepository;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(CastingHistoryReportController));

        public CastingHistoryReportController(IFilmConsumptionReportRowRepository filmConsumptionReportRowRepository)
        {
            _filmConsumptionReportRowRepository = filmConsumptionReportRowRepository;
        }

        [HttpGet]
        [Route("GetCastingHistoryReport")]
        public IActionResult GetCastingHistoryReport(int foundryId, string rtNo, string heatNo, string fpNo, int? coverageId)
        {
            try
            {
                return Ok(_filmConsumptionReportRowRepository.GetCastingHistoryReport(foundryId, rtNo ?? "", heatNo ?? "", fpNo ?? "", coverageId ?? -1));
            }
            catch (Exception ex)
            {
                _logger.Error("CastingHistoryReportController->GetCastingHistoryReport-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }
    }
}
