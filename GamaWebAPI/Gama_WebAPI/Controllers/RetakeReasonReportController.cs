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
    public class RetakeReasonReportController : ControllerBase
    {
        IRetakeReasonReportRowRepository _retakeReasonReportRowRepository;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(RetakeReasonReportController));

        public RetakeReasonReportController(IRetakeReasonReportRowRepository retakeReasonReportRowRepository)
        {
            _retakeReasonReportRowRepository = retakeReasonReportRowRepository;
        }

        [HttpGet]
        [Route("GetRetakeReasonReports")]
        public IActionResult GetRetakeReasonReports(int foundryId, DateTime? fromDate, DateTime? toDate, int? retakeReasonId, Guid userId)
        {
            try
            {
                return Ok(_retakeReasonReportRowRepository.GetAllRetakeReasonReportRows(foundryId, fromDate, toDate, retakeReasonId, userId));
            }
            catch (Exception ex)
            {
                _logger.Error("RetakeReasonReportController->GetRetakeReasonReports-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }
    }
}
