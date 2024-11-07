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
    public class FixedPatternController : Controller
    {
        HttpClient client;
        string url = string.Empty;
        private readonly IConfiguration config;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(FixedPatternController));

        public FixedPatternController(IConfiguration configuration)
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

        public JsonResult GetAllFixedPatterns()
        {
            List<FixedPatternViewModel> fixedPatterns = new List<FixedPatternViewModel>();
            UserViewModel userViewModel = Utilities.GetUserDetailsFromUserClaims(HttpContext);
            string weburl = url + "FixedPattern/GetAllFixedPatterns?userId=" + userViewModel.UserId;
            try
            {
                HttpResponseMessage responseMessage = client.GetAsync(weburl).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    fixedPatterns = JsonConvert.DeserializeObject<List<FixedPatternViewModel>>(responseData);
                }
                else
                {
                    _logger.Error("FixedPatternController->GetAllFixedPatterns-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = FixedPattern.ErrorWhileLoadingFixedPattern });
                }
            }
            catch (System.Net.Sockets.SocketException ex)
            {
                _logger.Error("FixedPatternController->GetAllFixedPatterns-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = FixedPattern.ErrorWhileLoadingFixedPattern });
            }

            return Json(new { isSuccess = true, fixedPatterns = fixedPatterns, message = FixedPattern.FixedPatternDetailsLoadedSuccessfully });
        }

        [HttpPost]
        public async Task<JsonResult> UpdateFixedPattern([FromBody] FixedPatternViewModel fixedPatternViewModel)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "FixedPattern";

                responseMessage = await client.PutAsJsonAsync(weburl, fixedPatternViewModel);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = FixedPattern.FixedPatternDetailsUpdatedSuccessfully });
                else
                {
                    _logger.Error("FixedPatternController->UpdateFixedPattern-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = FixedPattern.ErrorWhileUpdatingFixedPatternDetails });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("FixedPatternController->UpdateFixedPattern-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = FixedPattern.ErrorWhileUpdatingFixedPatternDetails });
            }
        }

        [HttpPost]
        public async Task<JsonResult> AddFixedPattern([FromBody] FixedPatternViewModel fixedPatternViewModel)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "FixedPattern";

                responseMessage = await client.PostAsJsonAsync(weburl, fixedPatternViewModel);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = FixedPattern.FixedPatternDetailsAddedSuccessfully });
                else
                {
                    _logger.Error("FixedPatternController->GetAllFilmTrAddFixedPatternansactions-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = FixedPattern.ErrorWhileAddingFixedPatternDetails });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("FixedPatternController->AddFixedPattern-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = FixedPattern.ErrorWhileAddingFixedPatternDetails });
            }
        }

        [HttpDelete]
        public async Task<JsonResult> DeleteFixedPattern(int fixedPatternId)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "FixedPattern?fixedPatternId=" + fixedPatternId;

                responseMessage = await client.DeleteAsync(weburl);

                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    bool deletedFP = JsonConvert.DeserializeObject<bool>(responseData);

                    return Json(new { isSuccess = true, message = FixedPattern.FixedPatternDeletedSuccessfully, deletedFP = deletedFP });
                }
                else
                {
                    _logger.Error("FilmTransactionController->DeleteFixedPattern-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = FixedPattern.ErrorWhileDeletingFixedPattern });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("FixedPatternController->DeleteFixedPattern-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = FixedPattern.ErrorWhileDeletingFixedPattern });
            }
        }

        public async Task<bool> FixedPatternExists(int fixedPatternId, string fpNo)
        {
            try
            {
                bool isFPNoExists = false;
                string weburl = url + string.Format("FixedPattern/FixedPatternExists?fixedPatternId={0}&fpNo={1}", fixedPatternId, fpNo);
                HttpResponseMessage responseMessage = await client.GetAsync(weburl);
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    isFPNoExists = JsonConvert.DeserializeObject<bool>(responseData);
                    return isFPNoExists;
                }
                else
                {
                    return isFPNoExists;
                }
            }
            catch (Exception ex)
            {
                _logger.Error("FixedPatternController->FixedPatternExists-> Exception : " + Logging.GetFullException(ex));
                return false;
            }
        }
    }
}
