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
    public class FilmSizeController : ControllerBase
    {
        IFilmSizeRepository _filmSizeRepository;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(FilmSizeController));

        public FilmSizeController(IFilmSizeRepository filmSizeRepository)
        {
            _filmSizeRepository = filmSizeRepository;
        }

        [HttpGet]
        [Route("GetAllFilmSizes")]
        public IActionResult GetAllFilmSizes()
        {
            try
            {
                return Ok(_filmSizeRepository.GetAllFilmSizes());
            }
            catch (Exception ex)
            {
                _logger.Error("FilmSizeController->GetAllFilmSizes-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpPut]
        public IActionResult UpdateFilmSize(FilmSizeViewModel energyViewModel)
        {
            try
            {
                _filmSizeRepository.UpdateFilmSize(energyViewModel);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("FilmSizeController->UpdateFilmSize-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpPost]
        public IActionResult AddFilmSize(FilmSizeViewModel energyViewModel)
        {
            try
            {
                _filmSizeRepository.AddFilmSize(energyViewModel);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("FilmSizeController->AddFilmSize-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpDelete]
        public IActionResult DeleteFilmSize(int filmSizeId)
        {
            try
            {
                _filmSizeRepository.DeleteFilmSize(filmSizeId);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("FilmSizeController->DeleteFilmSize-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }
    }
}
