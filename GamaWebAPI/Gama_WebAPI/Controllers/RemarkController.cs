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
    public class RemarkController : ControllerBase
    {
        IRemarkRepository _remarkRepository;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(RemarkController));

        public RemarkController(IRemarkRepository remarkRepository)
        {
            _remarkRepository = remarkRepository;
        }

        [HttpGet]
        [Route("GetAllRemarks")]
        public IActionResult GetAllRemarks()
        {
            try
            {
                return Ok(_remarkRepository.GetAllRemarks());
            }
            catch (Exception ex)
            {
                _logger.Error("RemarkController->GetAllRemarks-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }
    }
}
