using Gama_Model.ViewModel;
using Gama_Utilities.Resources;
using Gama_Utilities.Utility;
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
    public class FilmSizeController : Controller
    {
        HttpClient client;
        string url = string.Empty;
        private readonly IConfiguration config;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(FilmSizeController));

        public FilmSizeController(IConfiguration configuration)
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

        public JsonResult GetAllFilmSizes()
        {
            List<FilmSizeViewModel> allFilmSizes = new List<FilmSizeViewModel>();
            string weburl = url + "FilmSize/GetAllFilmSizes";
            try
            {
                HttpResponseMessage responseMessage = client.GetAsync(weburl).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    allFilmSizes = JsonConvert.DeserializeObject<List<FilmSizeViewModel>>(responseData);
                }
                else
                {
                    _logger.Error("FilmSizeController->GetAllFilmSizes-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = FilmSize.ErrorWhileLoadingFilmSize });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("FilmSizeController->GetAllFilmSizes-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = FilmSize.ErrorWhileLoadingFilmSize });
            }

            return Json(new { isSuccess = true, allFilmSizes = allFilmSizes, message = FilmSize.FilmSizeDetailsLoadedSuccessfully });
        }

        [HttpPost]
        public async Task<JsonResult> UpdateFilmSize([FromBody] FilmSizeViewModel filmSizeViewModel)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "FilmSize";

                responseMessage = await client.PutAsJsonAsync(weburl, filmSizeViewModel);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = FilmSize.FilmSizeDetailsUpdatedSuccessfully});
                else
                {
                    _logger.Error("FilmSizeController->UpdateFilmSize-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = FilmSize.ErrorWhileUpdatingFilmSizeDetails });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("FilmSizeController->UpdateFilmSize-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = FilmSize.ErrorWhileUpdatingFilmSizeDetails });
            }
        }

        [HttpPost]
        public async Task<JsonResult> AddFilmSize([FromBody] FilmSizeViewModel filmSizeViewModel)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "FilmSize";

                responseMessage = await client.PostAsJsonAsync(weburl, filmSizeViewModel);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = FilmSize.FilmSizeDetailsAddedSuccessfully });
                else
                {
                    _logger.Error("FilmSizeController->AddFilmSize-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = FilmSize.ErrorWhileAddingFilmSizeDetails });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("FilmSizeController->AddFilmSize-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = FilmSize.ErrorWhileAddingFilmSizeDetails });
            }
        }

        [HttpDelete]
        public async Task<JsonResult> DeleteFilmSize(int filmSizeId)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "FilmSize?filmSizeId=" + filmSizeId;

                responseMessage = await client.DeleteAsync(weburl);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = FilmSize.FilmSizeDeletedSuccessfully });
                else
                {
                    _logger.Error("FilmSizeController->DeleteFilmSize-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = FilmSize.ErrorWhileDeletingFilmSize });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("FilmSizeController->DeleteFilmSize-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = FilmSize.ErrorWhileDeletingFilmSize });
            }
        }
    }
}
