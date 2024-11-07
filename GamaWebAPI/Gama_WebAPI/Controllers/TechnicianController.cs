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
    public class TechnicianController : ControllerBase
    {
        ITechnicianRepository _technicianRepository;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(TechnicianController));

        public TechnicianController(ITechnicianRepository technicianRepository)
        {
            _technicianRepository = technicianRepository;
        }

        [HttpGet]
        [Route("GetAllTechnicians")]
        public IActionResult GetAllTechnicians()
        {
            try
            {
                return Ok(_technicianRepository.GetAllTechnicians());
            }
            catch (Exception ex)
            {
                _logger.Error("TechnicianController->GetAllTechnicians-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpPut]
        public IActionResult UpdateTechnician(TechnicianViewModel technicianViewModel)
        {
            try
            {
                _technicianRepository.UpdateTechnician(technicianViewModel);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("TechnicianController->UpdateTechnician-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpPost]
        public IActionResult AddTechnician(TechnicianViewModel technicianViewModel)
        {
            try
            {
                _technicianRepository.AddTechnician(technicianViewModel);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("TechnicianController->AddTechnician-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpDelete]
        public IActionResult DeleteTechnician(int technicianId)
        {
            try
            {
                _technicianRepository.DeleteTechnician(technicianId);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("TechnicianController->DeleteTechnician-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }
    }
}
