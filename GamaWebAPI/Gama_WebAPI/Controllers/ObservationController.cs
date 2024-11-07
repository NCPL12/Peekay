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
    public class ObservationController : ControllerBase
    {
        IObservationRepository _observationRepository;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(ObservationController));

        public ObservationController(IObservationRepository observationRepository)
        {
            _observationRepository = observationRepository;            
        }

        [HttpGet]
        [Route("GetAllObservations")]
        public IActionResult GetAllObservations()
        {
            try
            {
                return Ok(_observationRepository.GetAllObservations());
            }
            catch (Exception ex)
            {
                _logger.Error("ObservationController->GetAllObservations-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpPut]
        public IActionResult UpdateObservation(ObservationViewModel observationViewModel)
        {
            try
            {
                _observationRepository.UpdateObservation(observationViewModel);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("ObservationController->UpdateObservation-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpPost]
        public IActionResult AddObservation(ObservationViewModel observationViewModel)
        {
            try
            {
                _observationRepository.AddObservation(observationViewModel);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("ObservationController->AddObservation-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpDelete]
        public IActionResult DeleteObservation(int observationId)
        {
            try
            {
                _observationRepository.DeleteObservation(observationId);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("ObservationController->DeleteObservation-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }
    }
}
