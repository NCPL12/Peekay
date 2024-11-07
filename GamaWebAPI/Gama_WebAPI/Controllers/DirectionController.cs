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
    public class DirectionController : ControllerBase
    {
        IDirectionRepository _directionRepository;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(DirectionController));

        public DirectionController(IDirectionRepository directionRepository)
        {
            _directionRepository = directionRepository;            
        }

        [HttpGet]
        [Route("GetAllDirections")]
        public IActionResult GetAllDirections()
        {
            try
            {
                return Ok(_directionRepository.GetAllDirections());
            }
            catch (Exception ex)
            {
                _logger.Error("DirectionController->GetAllDirections-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }
    }
}
