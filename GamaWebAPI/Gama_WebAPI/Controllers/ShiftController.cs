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
    public class ShiftController : ControllerBase
    {
        IShiftRepository _shiftRepository;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(ShiftController));

        public ShiftController(IShiftRepository shiftRepository)
        {
            _shiftRepository = shiftRepository;
        }

        [HttpGet]
        [Route("GetAllShifts")]
        public IActionResult GetAllShifts()
        {
            try
            {
                return Ok(_shiftRepository.GetAllShifts());
            }
            catch (Exception ex)
            {
                _logger.Error("ShiftController->GetAllShifts-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }
    }
}
