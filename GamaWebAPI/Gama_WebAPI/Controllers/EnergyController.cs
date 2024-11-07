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
    public class EnergyController : ControllerBase
    {
        IEnergyRepository _energyRepository;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(EnergyController));

        public EnergyController(IEnergyRepository energyRepository)
        {
            _energyRepository = energyRepository;
        }

        [HttpGet]
        [Route("GetAllEnergies")]
        public IActionResult GetAllEnergies()
        {
            try
            {
                return Ok(_energyRepository.GetAllEnergies());
            }
            catch (Exception ex)
            {
                _logger.Error("EnergyController->GetAllEnergies-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpPut]
        public IActionResult UpdateEnergy(EnergyViewModel energyViewModel)
        {
            try
            {
                _energyRepository.UpdateEnergy(energyViewModel);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("EnergyController->UpdateFoundry-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpPost]
        public IActionResult AddEnergy(EnergyViewModel energyViewModel)
        {
            try
            {
                _energyRepository.AddEnergy(energyViewModel);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("EnergyController->AddEnergy-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpDelete]
        public IActionResult DeleteEnergy(int energyId)
        {
            try
            {
                _energyRepository.DeleteEnergy(energyId);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("EnergyController->DeleteEnergy-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }
    }
}
