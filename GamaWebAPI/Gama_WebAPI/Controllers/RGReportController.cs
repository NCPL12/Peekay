using Gama_Model.ViewModel;
using Gama_Utilities.Utility;
using Gama_WebAPI.Repository.Interface;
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
    public class RGReportController : Controller
    {
        IRGReportRepository _rgReportRepository;
        IRGStatusRepository _rgStatusRepository;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(RGReportController));

        public RGReportController(IRGReportRepository rgReportRepository, IRGStatusRepository rgStatusRepository)
        {
            _rgReportRepository = rgReportRepository;
            _rgStatusRepository = rgStatusRepository;
        }

        [HttpGet]
        [Route("GetRGReportsByDate")]
        public IActionResult GetRGReportsByDate(int foundryId, Guid userId, DateTime? fromDate, DateTime? toDate, string rtNo = "", string heatNo = "", int? coverageId = -1)
        {
            try
            {
                return Ok(_rgReportRepository.GetRGReportsByDate(foundryId, fromDate, toDate, rtNo ?? "", heatNo ?? "", coverageId ?? -1, userId));
            }
            catch (Exception ex)
            {
                _logger.Error("RGReportController->GetRGReportsByDate-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpGet]
        [Route("GetRGReport")]
        public IActionResult GetRGReport(int rgReportId)
        {
            try
            {
                return Ok(_rgReportRepository.GetRGReport(rgReportId));
            }
            catch (Exception ex)
            {
                _logger.Error("RGReportController->GetRGReport-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpPut]
        public IActionResult UpdateRGReport(RGReportViewModel rgReportViewModel)
        {
            try
            {
                _rgReportRepository.UpdateRGReport(rgReportViewModel);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("RGReportController->UpdateRGReport-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpPost]
        public IActionResult AddRGReport(RGReportViewModel rgReportViewModel)
        {
            try
            {
                _rgReportRepository.AddRGReport(rgReportViewModel);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("RGReportController->AddRGReport-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpDelete]
        public IActionResult DeleteRGReport(int rgReportId)
        {
            try
            {
                _rgReportRepository.DeleteRGReport(rgReportId);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("RGReportController->DeleteRGReport-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpGet]
        [Route("GetAllTechniques")]
        public IActionResult GetAllTechniques()
        {
            try
            {
                return Ok(_rgReportRepository.GetAllTechniques());
            }
            catch (Exception ex)
            {
                _logger.Error("RGReportController->GetAllTechniques-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpGet]
        [Route("GetNewRGReport")]
        public IActionResult GetNewRGReport(string strFPNo, string strCoverage, string rtNo, bool isDirectlyReshoot, Guid userId)
        {
            try
            {
                return Ok(_rgReportRepository.GetNewRGReport(strFPNo, strCoverage, rtNo, isDirectlyReshoot, userId));
            }
            catch (Exception ex)
            {
                _logger.Error("RGReportController->GetRGReport-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpGet]
        [Route("GetEndCustomerNames")]
        public IActionResult GetEndCustomerNames(Guid userId)
        {
            try
            {
                return Ok(_rgReportRepository.GetEndCustomerNames(userId));
            }
            catch (Exception ex)
            {
                _logger.Error("RGReportController->GetRGReport-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpGet]
        [Route("GetAllRGStatuses")]
        public IActionResult GetAllRGStatuses()
        {
            try
            {
                return Ok(_rgStatusRepository.GetAllRGStatuses());
            }
            catch (Exception ex)
            {
                _logger.Error("RGReportController->GetAllRGStatuses-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpGet]
        [Route("GetFinalRTReport")]
        public IActionResult GetFinalRTReport(string rtNo, string filter = "False")
        {
            try
            {
                return Ok(_rgReportRepository.GetFinalRTReport(rtNo, filter));
            }
            catch (Exception ex)
            {
                _logger.Error("RGReportController->GetFinalRTReport-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpGet]
        [Route("GetDummyAddressStickers")]
        public IActionResult GetDummyAddressStickers(string fixedPatternNo, int strCoverage, string rtNo, int cellNo)
        {
            try
            {
                return Ok(_rgReportRepository.GetDummyAddressStickers(fixedPatternNo, strCoverage, rtNo, cellNo));
            }
            catch (Exception ex)
            {
                _logger.Error("RGReportController->GetDummyAddressStickers-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpGet]
        [Route("GetAddressStickers")]
        public IActionResult GetAddressStickers(string reportNo, int cellNo, int reportID)
        {
            try
            {
                return Ok(_rgReportRepository.GetAddressStickers(reportNo, cellNo, reportID));
            }
            catch (Exception ex)
            {
                _logger.Error("RGReportController->GetAddressStickers-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }
    }
}
