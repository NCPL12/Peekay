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
    public class ThicknessRangeForEnergyController : Controller
    {
        HttpClient client;
        string url = string.Empty;
        private readonly IConfiguration config;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(ThicknessRangeForEnergyController));

        public ThicknessRangeForEnergyController(IConfiguration configuration)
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

        public JsonResult GetAllThicknessRangeForEnergies()
        {
            List<ThicknessRangeForEnergyViewModel> allThicknessRangeForEnergies = new List<ThicknessRangeForEnergyViewModel>();
            string weburl = url + "ThicknessRangeForEnergy/GetAllThicknessRangeForEnergies";
            try
            {
                HttpResponseMessage responseMessage = client.GetAsync(weburl).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    allThicknessRangeForEnergies = JsonConvert.DeserializeObject<List<ThicknessRangeForEnergyViewModel>>(responseData);
                }
                else
                {
                    _logger.Error("ThicknessRangeForEnergyController->GetAllThicknessRangeForEnergies-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = ThicknessToEnergyType.ErrorWhileLoadingThicknessToEnergyType });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("ThicknessRangeForEnergyController->GetAllThicknessRangeForEnergies-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = ThicknessToEnergyType.ErrorWhileLoadingThicknessToEnergyType });
            }

            return Json(new { isSuccess = true, allThicknessRangeForEnergies = allThicknessRangeForEnergies, message = ThicknessToEnergyType.ThicknessToEnergyTypeDetailsLoadedSuccessfully });
        }

        [HttpPost]
        public async Task<JsonResult> UpdateThicknessRangeForEnergy([FromBody] ThicknessRangeForEnergyViewModel thicknessRangeForEnergyViewModel)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "ThicknessRangeForEnergy";

                responseMessage = await client.PutAsJsonAsync(weburl, thicknessRangeForEnergyViewModel);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = ThicknessToEnergyType.ThicknessToEnergyTypeDetailsUpdatedSuccessfully});
                else
                {
                    _logger.Error("ThicknessRangeForEnergyController->UpdateThicknessRangeForEnergy-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = ThicknessToEnergyType.ErrorWhileUpdatingThicknessToEnergyTypeDetails });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("ThicknessRangeForEnergyController->UpdateThicknessRangeForEnergy-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = ThicknessToEnergyType.ErrorWhileUpdatingThicknessToEnergyTypeDetails });
            }
        }

        [HttpPost]
        public async Task<JsonResult> AddThicknessRangeForEnergy([FromBody] ThicknessRangeForEnergyViewModel thicknessRangeForEnergyViewModel)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "ThicknessRangeForEnergy";

                responseMessage = await client.PostAsJsonAsync(weburl, thicknessRangeForEnergyViewModel);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = ThicknessToEnergyType.ThicknessToEnergyTypeDetailsAddedSuccessfully });
                else
                {
                    _logger.Error("ThicknessRangeForEnergyController->AddThicknessRangeForEnergy-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = ThicknessToEnergyType.ErrorWhileAddingThicknessToEnergyTypeDetails });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("ThicknessRangeForEnergyController->AddThicknessRangeForEnergy-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = ThicknessToEnergyType.ErrorWhileAddingThicknessToEnergyTypeDetails });
            }
        }

        [HttpDelete]
        public async Task<JsonResult> DeleteThicknessRangeForEnergy(int thicknessRangeForEnergyId)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "ThicknessRangeForEnergy?thicknessRangeForEnergyId=" + thicknessRangeForEnergyId;

                responseMessage = await client.DeleteAsync(weburl);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = ThicknessToEnergyType.ThicknessToEnergyTypeDeletedSuccessfully });
                else
                {
                    _logger.Error("ThicknessRangeForEnergyController->DeleteThicknessRangeForEnergy-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = ThicknessToEnergyType.ErrorWhileDeletingThicknessToEnergyType });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("ThicknessRangeForEnergyController->DeleteThicknessRangeForEnergy-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = ThicknessToEnergyType.ErrorWhileDeletingThicknessToEnergyType });
            }
        }
    }
}
