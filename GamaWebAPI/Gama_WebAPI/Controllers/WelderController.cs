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
    public class WelderController : ControllerBase
    {
        IWelderRepository _welderRepository;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(WelderController));

        public WelderController(IWelderRepository welderRepository)
        {
            _welderRepository = welderRepository;            
        }

        [HttpGet]
        [Route("GetAllWelders")]
        public IActionResult GetAllWelders()
        {
            try
            {
                return Ok(_welderRepository.GetAllWelders());
            }
            catch (Exception ex)
            {
                _logger.Error("WelderController->GetAllWelders-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpPut]
        public IActionResult UpdateWelder(WelderViewModel welderViewModel)
        {
            try
            {
                _welderRepository.UpdateWelder(welderViewModel);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("WelderController->UpdateWelder-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpPost]
        public IActionResult AddWelder(WelderViewModel welderViewModel)
        {
            try
            {
                _welderRepository.AddWelder(welderViewModel);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("WelderController->AddWelder-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpDelete]
        public IActionResult DeleteWelder(int welderId)
        {
            try
            {
                _welderRepository.DeleteWelder(welderId);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("WelderController->DeleteWelder-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }
    }
}
