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
    public class FilmTransactionController : ControllerBase
    {
        IFilmTransactionRepository _filmTransactionRepository;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(FilmTransactionController));

        public FilmTransactionController(IFilmTransactionRepository filmTransactionRepository)
        {
            _filmTransactionRepository = filmTransactionRepository;
        }

        [HttpGet]
        [Route("GetAllFilmTransactions")]
        public IActionResult GetAllFilmTransactions()
        {
            try
            {
                return Ok(_filmTransactionRepository.GetAllFilmTransactions());
            }
            catch (Exception ex)
            {
                _logger.Error("FilmTransactionController->GetAllFilmTransactions-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpGet]
        [Route("GetAllFilmTransactionsByDate")]
        public IActionResult GetAllFilmTransactionsByDate(DateTime fromDate, DateTime toDate, Guid userId)
        {
            try
            {
                return Ok(_filmTransactionRepository.GetAllFilmTransactions(fromDate, toDate, userId));
            }
            catch (Exception ex)
            {
                _logger.Error("FilmTransactionController->GetAllFilmTransactionsByDate-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpPut]
        public IActionResult UpdateFilmTransaction(FilmTransactionViewModel filmTransactionViewModel)
        {
            try
            {
                _filmTransactionRepository.UpdateFilmTransaction(filmTransactionViewModel);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("FilmTransactionController->UpdateFilmTransaction-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpPost]
        public IActionResult AddFilmTransaction(FilmTransactionViewModel filmTransactionViewModel)
        {
            try
            {
                _filmTransactionRepository.AddFilmTransaction(filmTransactionViewModel);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("FilmTransactionController->AddFilmTransaction-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpDelete]
        public IActionResult DeleteFilmTransaction(int filmTransactionId)
        {
            try
            {
                _filmTransactionRepository.DeleteFilmTransaction(filmTransactionId);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("FilmTransactionController->DeleteFilmTransaction-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }
    }
}
