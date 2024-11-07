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
    public class ThicknessRangeForEnergyController : ControllerBase
    {
        IThicknessRangeForEnergyRepository _thicknessRangeForEnergyRepository;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(ThicknessRangeForEnergyController));

        public ThicknessRangeForEnergyController(IThicknessRangeForEnergyRepository thicknessRangeForEnergyRepository)
        {
            _thicknessRangeForEnergyRepository = thicknessRangeForEnergyRepository;
        }

        [HttpGet]
        [Route("GetAllThicknessRangeForEnergies")]
        public IActionResult GetAllThicknessRangeForEnergies()
        {
            try
            {
                return Ok(_thicknessRangeForEnergyRepository.GetAllThicknessRangeForEnergies());
            }
            catch (Exception ex)
            {
                _logger.Error("ThicknessRangeForEnergyController->GetAllThicknessRangeForEnergies-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpPut]
        public IActionResult UpdateThicknessRangeForEnergy(ThicknessRangeForEnergyViewModel thicknessRangeForEnergyViewModel)
        {
            try
            {
                _thicknessRangeForEnergyRepository.UpdateThicknessRangeForEnergy(thicknessRangeForEnergyViewModel);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("ThicknessRangeForEnergyController->UpdateThicknessRangeForEnergy-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpPost]
        public IActionResult AddThicknessRangeForEnergy(ThicknessRangeForEnergyViewModel thicknessRangeForEnergyViewModel)
        {
            try
            {
                _thicknessRangeForEnergyRepository.AddThicknessRangeForEnergy(thicknessRangeForEnergyViewModel);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("ThicknessRangeForEnergyController->AddThicknessRangeForEnergy-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpDelete]
        public IActionResult DeleteThicknessRangeForEnergy(int thicknessRangeForEnergyId)
        {
            try
            {
                _thicknessRangeForEnergyRepository.DeleteThicknessRangeForEnergy(thicknessRangeForEnergyId);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("ThicknessRangeForEnergyController->DeleteThicknessRangeForEnergy-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }
    }
}
