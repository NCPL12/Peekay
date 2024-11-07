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
    public class FilmStockReportController : ControllerBase
    {
        IFilmStockReportRowRepository _filmStockReportRowRepository;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(FilmStockReportController));

        public FilmStockReportController(IFilmStockReportRowRepository filmStockReportRowRepository)
        {
            _filmStockReportRowRepository = filmStockReportRowRepository;
        }

        [HttpGet]
        [Route("GetFilmStockReport")]
        public IActionResult GetFilmStockReport(int foundryId, DateTime fromDate, DateTime toDate)
        {
            try
            {
                return Ok(_filmStockReportRowRepository.GetAllFilmStockReportRows(foundryId, fromDate, toDate));
            }
            catch (Exception ex)
            {
                _logger.Error("FilmStockReportController->GetFilmStockReport-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }
    }
}
