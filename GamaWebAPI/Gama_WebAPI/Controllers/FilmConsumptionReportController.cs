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
    public class FilmConsumptionReportController : ControllerBase
    {
        IFilmConsumptionReportRowRepository _filmConsumptionReportRowRepository;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(FilmConsumptionReportController));

        public FilmConsumptionReportController(IFilmConsumptionReportRowRepository filmConsumptionReportRowRepository)
        {
            _filmConsumptionReportRowRepository = filmConsumptionReportRowRepository;
        }

        [HttpGet]
        [Route("GetFilmConsumptionReport")]
        public IActionResult GetFilmConsumptionReport(int foundryId, DateTime fromDate, DateTime toDate)
        {
            try
            {
                return Ok(_filmConsumptionReportRowRepository.GetFilmConsumptionReport(foundryId, fromDate, toDate));
            }
            catch (Exception ex)
            {
                _logger.Error("FilmConsumptionReportController->GetFilmConsumptionReport-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }
    }
}
