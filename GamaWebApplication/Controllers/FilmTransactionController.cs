using Gama_Model.ViewModel;
using Gama_Utilities.Resources;
using Gama_Utilities.Utility;
using GamaWebApplication.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using GamaWebApplication.Filters;

namespace GamaWebApplication.Controllers
{
    [SessionTimeout]
    public class FilmTransactionController : Controller
    {
        HttpClient client;
        string url = string.Empty;
        private readonly IConfiguration config;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(FilmTransactionController));

        public FilmTransactionController(IConfiguration configuration)
        {
            config = configuration;
            url = config.GetSection("WebAPIUrl").Value;

            client = new HttpClient();
            client.BaseAddress = new Uri(url);
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        public IActionResult Index()
        {
            return View();
        }


        public JsonResult GetAllFilmTransactions()
        {
            List<FilmTransactionViewModel> filmTransactions = new List<FilmTransactionViewModel>();
            string weburl = url + "FilmTransaction/GetAllFilmTransactions";
            try
            {
                HttpResponseMessage responseMessage = client.GetAsync(weburl).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    filmTransactions = JsonConvert.DeserializeObject<List<FilmTransactionViewModel>>(responseData);
                }
                else
                {
                    _logger.Error("FilmTransactionController->GetAllFilmTransactions-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = FilmTransaction.ErrorWhileLoadingFilmTransaction });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("FilmTransactionController->GetAllFilmTransactions-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = FilmTransaction.ErrorWhileLoadingFilmTransaction });
            }

            return Json(new { isSuccess = true, filmTransactions = filmTransactions, message = FilmTransaction.FilmTransactionDetailsLoadedSuccessfully });
        }

        public JsonResult GetAllFilmTransactionsByDate(DateTime fromDate, DateTime toDate)
        {
            List<FilmTransactionViewModel> filmTransactions = new List<FilmTransactionViewModel>();
            UserViewModel userViewModel = Utilities.GetUserDetailsFromUserClaims(HttpContext);
            string weburl = url + string.Format("FilmTransaction/GetAllFilmTransactionsByDate?fromDate={0}&toDate={1}&userId={2}", fromDate.ToString("yyyy/MM/dd"), toDate.ToString("yyyy/MM/dd"), userViewModel.UserId);
            try
            {
                HttpResponseMessage responseMessage = client.GetAsync(weburl).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    filmTransactions = JsonConvert.DeserializeObject<List<FilmTransactionViewModel>>(responseData);
                }
                else
                {
                    _logger.Error("FilmTransactionController->GetAllFilmTransactionsByDate-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = FilmTransaction.ErrorWhileLoadingFilmTransaction });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("FilmTransactionController->GetAllFilmTransactionsByDate-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = FilmTransaction.ErrorWhileLoadingFilmTransaction });
            }

            return Json(new { isSuccess = true, filmTransactions = filmTransactions, message = FilmTransaction.FilmTransactionDetailsLoadedSuccessfully });
        }

        [HttpPost]
        public async Task<JsonResult> UpdateFilmTransaction([FromBody] FilmTransactionViewModel filmTransactionViewModel)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "FilmTransaction";

                responseMessage = await client.PutAsJsonAsync(weburl, filmTransactionViewModel);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = FilmTransaction.FilmTransactionDetailsUpdatedSuccessfully });
                else
                {
                    _logger.Error("FilmTransactionController->UpdateFilmTransaction-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = FilmTransaction.ErrorWhileUpdatingFilmTransactionDetails });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("FilmTransactionController->UpdateFilmTransaction-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = FilmTransaction.ErrorWhileUpdatingFilmTransactionDetails });
            }
        }

        [HttpPost]
        public async Task<JsonResult> AddFilmTransaction([FromBody] FilmTransactionViewModel filmTransactionViewModel)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "FilmTransaction";

                responseMessage = await client.PostAsJsonAsync(weburl, filmTransactionViewModel);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = FilmTransaction.FilmTransactionDetailsAddedSuccessfully });
                else
                {
                    _logger.Error("FilmTransactionController->AddFilmTransaction-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = FilmTransaction.ErrorWhileAddingFilmTransactionDetails });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("FilmTransactionController->AddFilmTransaction-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = FilmTransaction.ErrorWhileAddingFilmTransactionDetails });
            }
        }

        [HttpDelete]
        public async Task<JsonResult> DeleteFilmTransaction(int filmTransactionId)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "FilmTransaction?filmTransactionId=" + filmTransactionId;

                responseMessage = await client.DeleteAsync(weburl);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = FilmTransaction.FilmTransactionDeletedSuccessfully });
                else
                {
                    _logger.Error("FilmTransactionController->DeleteFilmTransaction-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = FilmTransaction.ErrorWhileDeletingFilmTransaction });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("FilmTransactionController->DeleteFilmTransaction-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = FilmTransaction.ErrorWhileDeletingFilmTransaction });
            }
        }

        public JsonResult GetAllDirections()
        {
            List<DirectionViewModel> directions = new List<DirectionViewModel>();
            string weburl = url + string.Format("Direction/GetAllDirections");
            try
            {
                HttpResponseMessage responseMessage = client.GetAsync(weburl).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    directions = JsonConvert.DeserializeObject<List<DirectionViewModel>>(responseData);
                }
                else
                {
                    _logger.Error("FilmTransactionController->GetAllDirections-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = Direction.ErrorWhileLoadingDirection });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("FilmTransactionController->GetAllDirections-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = Direction.ErrorWhileLoadingDirection });
            }

            return Json(new { isSuccess = true, directions = directions, message = Direction.DirectionDetailsLoadedSuccessfully });
        }
    }
}
