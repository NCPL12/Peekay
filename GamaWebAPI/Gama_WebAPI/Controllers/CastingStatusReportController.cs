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
    public class CastingStatusReportController : ControllerBase
    {
        IRTStatusReportRowRepository _rtStatusReportRowRepository;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(CastingStatusReportController));

        public CastingStatusReportController(IRTStatusReportRowRepository rtStatusReportRowRepository)
        {
            _rtStatusReportRowRepository = rtStatusReportRowRepository;            
        }

        [HttpGet]
        [Route("GetRTStatus")]
        public IActionResult GetRTStatus(int foundryId, DateTime? fromDate, DateTime? toDate, string rtNo = "", string heatNo = "", string fpNo = "", int? coverageId = -1)
        {
            try
            {
                return Ok(_rtStatusReportRowRepository.GetAllRTStatusReportRows(foundryId, fromDate, toDate, rtNo ?? "", heatNo ?? "", fpNo ?? "", coverageId ?? -1));
            }
            catch (Exception ex)
            {
                _logger.Error("CastingStatusReportController->GetRTStatus-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }
    }
}
