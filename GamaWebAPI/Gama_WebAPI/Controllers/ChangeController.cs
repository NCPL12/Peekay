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
    public class ChangeController : ControllerBase
    {
        IChangeRepository _changeRepository;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(ChangeController));

        public ChangeController(IChangeRepository changeRepository)
        {
            _changeRepository = changeRepository;
        }

        [HttpGet]
        [Route("GetAllChanges")]
        public IActionResult GetAllChanges(int foundryId, DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                return Ok(_changeRepository.GetAllChanges(foundryId, fromDate, toDate));
            }
            catch (Exception ex)
            {
                _logger.Error("ChangeController->GetAllChanges-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }
    }
}
