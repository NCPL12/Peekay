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
    public class WelderController : Controller
    {
        HttpClient client;
        string url = string.Empty;
        private readonly IConfiguration config;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(WelderController));

        public WelderController(IConfiguration configuration)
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

        public JsonResult GetAllWelders()
        {
            List<WelderViewModel> allWelders = new List<WelderViewModel>();
            string weburl = url + "Welder/GetAllWelders";
            try
            {
                HttpResponseMessage responseMessage = client.GetAsync(weburl).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    allWelders = JsonConvert.DeserializeObject<List<WelderViewModel>>(responseData);
                }
                else
                {
                    _logger.Error("WelderController->GetAllWelders-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = Welder.ErrorWhileLoadingWelder });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("WelderController->GetAllWelders-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = Welder.ErrorWhileLoadingWelder });
            }
            return Json(new { isSuccess = true, allWelders = allWelders, message = Welder.WelderDetailsLoadedSuccessfully});
        }

        [HttpPost]
        public async Task<JsonResult> UpdateWelder([FromBody] WelderViewModel welderViewModel)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "Welder";

                responseMessage = await client.PutAsJsonAsync(weburl, welderViewModel);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = Welder.WelderDetailsUpdatedSuccessfully });
                else
                {
                    _logger.Error("WelderController->UpdateWelder-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = Welder.ErrorWhileUpdatingWelderDetails });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("WelderController->UpdateWelder-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = Welder.ErrorWhileUpdatingWelderDetails });
            }
        }

        [HttpPost]
        public async Task<JsonResult> AddWelder([FromBody] WelderViewModel welderViewModel)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "Welder";

                responseMessage = await client.PostAsJsonAsync(weburl, welderViewModel);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = Welder.WelderDetailsAddedSuccessfully });
                else
                {
                    _logger.Error("WelderController->AddWelder-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = Welder.ErrorWhileAddingWelderDetails });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("WelderController->AddWelder-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = Welder.ErrorWhileAddingWelderDetails });
            }
        }

        [HttpDelete]
        public async Task<JsonResult> DeleteWelder(int welderId)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "Welder?welderId=" + welderId;

                responseMessage = await client.DeleteAsync(weburl);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = Welder.WelderDeletedSuccessfully });
                else
                {
                    _logger.Error("WelderController->DeleteWelder-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = Welder.ErrorWhileDeletingWelder });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("WelderController->DeleteWelder-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = Welder.ErrorWhileDeletingWelder });
            }
        }
    }
}
