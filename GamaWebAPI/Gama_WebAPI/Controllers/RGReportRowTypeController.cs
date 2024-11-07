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
    public class RGReportRowTypeController : ControllerBase
    {
        IRGReportRowTypeRepository _rgReportRowTypeRepository;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(RemarkController));

        public RGReportRowTypeController(IRGReportRowTypeRepository rgReportRowTypeRepository)
        {
            _rgReportRowTypeRepository = rgReportRowTypeRepository;
        }

        [HttpGet]
        [Route("GetAllRGReportRowTypes")]
        public IActionResult GetAllRGReportRowTypes()
        {
            try
            {
                return Ok(_rgReportRowTypeRepository.GetAllRGReportRowTypes());
            }
            catch (Exception ex)
            {
                _logger.Error("RGReportRowTypeController->GetAllRGReportRowTypes-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }
    }
}
