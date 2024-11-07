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
    public class ShiftwisePerformanceReportController : ControllerBase
    {
        IShiftWisePerformanceRowRepository _shiftWisePerformanceRowRepository;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(ShiftwisePerformanceReportController));

        public ShiftwisePerformanceReportController(IShiftWisePerformanceRowRepository shiftWisePerformanceRowRepository)
        {
            _shiftWisePerformanceRowRepository = shiftWisePerformanceRowRepository;
        }

        [HttpGet]
        [Route("GetShiftWisePerformanceReport")]
        public IActionResult GetShiftWisePerformanceReport(DateTime fromDate, DateTime toDate, int technicianId = -1)
        {
            try
            {
                return Ok(_shiftWisePerformanceRowRepository.GetShiftWisePerformanceReport(fromDate, toDate, technicianId));
            }
            catch (Exception ex)
            {
                _logger.Error("ShiftwisePerformanceReportController->GetShiftWisePerformanceReport-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }
    }
}
