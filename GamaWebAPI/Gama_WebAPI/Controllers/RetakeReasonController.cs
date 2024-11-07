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
    public class RetakeReasonController : ControllerBase
    {
        IRetakeReasonRepository _retakeReasonRepository;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(RetakeReasonController));

        public RetakeReasonController(IRetakeReasonRepository retakeReasonRepository)
        {
            _retakeReasonRepository = retakeReasonRepository;
        }

        [HttpGet]
        [Route("GetAllRetakeReasons")]
        public IActionResult GetAllRetakeReasons()
        {
            try
            {
                return Ok(_retakeReasonRepository.GetAllRetakeReasons());
            }
            catch (Exception ex)
            {
                _logger.Error("RetakeReasonController->GetAllRetakeReasons-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpPut]
        public IActionResult UpdateRetakeReason(RetakeReasonViewModel retakeReasonViewModel)
        {
            try
            {
                _retakeReasonRepository.UpdateRetakeReason(retakeReasonViewModel);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("RetakeReasonController->UpdateRetakeReason-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpPost]
        public IActionResult AddRetakeReason(RetakeReasonViewModel retakeReasonViewModel)
        {
            try
            {
                _retakeReasonRepository.AddRetakeReason(retakeReasonViewModel);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("RetakeReasonController->AddRetakeReason-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpDelete]
        public IActionResult DeleteRetakeReason(int retakeReasonId)
        {
            try
            {
                _retakeReasonRepository.DeleteRetakeReason(retakeReasonId);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("RetakeReasonController->DeleteRetakeReason-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }
    }
}
