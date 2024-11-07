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
    public class FoundryController : Controller
    {
        HttpClient client;
        string url = string.Empty;
        private readonly IConfiguration config;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(FoundryController));

        public FoundryController(IConfiguration configuration)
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


        public JsonResult GetAllFoundries()
        {
            List<FoundryViewModel> foundries = new List<FoundryViewModel>();
            string weburl = url + "Foundry/GetAllFoundries";
            try
            {
                HttpResponseMessage responseMessage = client.GetAsync(weburl).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    foundries = JsonConvert.DeserializeObject<List<FoundryViewModel>>(responseData);
                }
                else
                {
                    _logger.Error("FoundryController->GetAllFoundries-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = Foundry.ErrorWhileLoadingFoundry });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("FoundryController->GetAllFoundries-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = Foundry.ErrorWhileLoadingFoundry });
            }

            return Json(new { isSuccess = true, foundries = foundries, message = Foundry.FoundryDetailsLoadedSuccessfully});
        }

        [HttpPost]
        public async Task<JsonResult> UpdateFoundry([FromBody] FoundryViewModel foundryViewModel)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "Foundry";

                responseMessage = await client.PutAsJsonAsync(weburl, foundryViewModel);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = Foundry.FoundryDetailsLoadedSuccessfully });
                else
                {
                    _logger.Error("FoundryController->UpdateFoundry-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = Foundry.ErrorWhileUpdatingFoundryDetails });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("FoundryController->UpdateFoundry-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = Foundry.ErrorWhileUpdatingFoundryDetails });
            }
        }

        [HttpPost]
        public async Task<JsonResult> AddFoundry([FromBody] FoundryViewModel foundryViewModel)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "Foundry";

                responseMessage = await client.PostAsJsonAsync(weburl, foundryViewModel);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = Foundry.FoundryDetailsAddedSuccessfully });
                else
                {
                    _logger.Error("FoundryController->AddFoundry-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = Foundry.ErrorWhileAddingFoundryDetails });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("FoundryController->AddFoundry-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = Foundry.ErrorWhileAddingFoundryDetails });
            }
        }

        [HttpDelete]
        public async Task<JsonResult> DeleteFoundry(int foundryId)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "Foundry?foundryId=" + foundryId;

                responseMessage = await client.DeleteAsync(weburl);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = Foundry.FoundryDeletedSuccessfully });
                else
                {
                    _logger.Error("FoundryController->DeleteFoundry-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = Foundry.ErrorWhileDeletingFoundry });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("FoundryController->DeleteFoundry-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = Foundry.ErrorWhileDeletingFoundry });
            }
        }
    }
}
