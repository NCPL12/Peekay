using Gama_Model.ViewModel;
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
    public class AcceptanceAsPerController : ControllerBase
    {
        IAcceptanceAsPerRepository _acceptanceAsPerRepository;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(AcceptanceAsPerController));

        public AcceptanceAsPerController(IAcceptanceAsPerRepository acceptanceAsPerRepository)
        {
            _acceptanceAsPerRepository = acceptanceAsPerRepository;
        }

        [HttpGet]
        [Route("GetAllAcceptanceAsPer")]
        public IActionResult GetAllAcceptanceAsPer()
        {
            try
            {
                return Ok(_acceptanceAsPerRepository.GetAllAcceptanceAsPer());
            }
            catch (Exception ex)
            {
                _logger.Error("AcceptanceAsPerController->GetAllAcceptanceAsPer-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpPut]
        public IActionResult UpdateAcceptanceAsPer(AcceptanceAsPerViewModel acceptanceAsPerViewModel)
        {
            try
            {
                _acceptanceAsPerRepository.UpdateAcceptanceAsPer(acceptanceAsPerViewModel);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("AcceptanceAsPerController->UpdateAcceptanceAsPer-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpPost]
        public IActionResult AddAcceptanceAsPer(AcceptanceAsPerViewModel acceptanceAsPerViewModel)
        {
            try
            {
                _acceptanceAsPerRepository.AddAcceptanceAsPer(acceptanceAsPerViewModel);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("AcceptanceAsPerController->AddAcceptanceAsPer-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpDelete]
        public IActionResult DeleteAcceptanceAsPer(int acceptanceAsPerId)
        {
            try
            {
                _acceptanceAsPerRepository.DeleteAcceptanceAsPer(acceptanceAsPerId);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("AcceptanceAsPerController->DeleteAcceptanceAsPer-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }
    }
}
