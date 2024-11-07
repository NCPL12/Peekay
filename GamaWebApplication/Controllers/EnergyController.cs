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
    public class EnergyController : Controller
    {
        HttpClient client;
        string url = string.Empty;
        private readonly IConfiguration config;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(EnergyController));

        public EnergyController(IConfiguration configuration)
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

        public JsonResult GetAllEnergies()
        {
            List<EnergyViewModel> energies = new List<EnergyViewModel>();
            string weburl = url + "Energy/GetAllEnergies";
            try
            {
                HttpResponseMessage responseMessage = client.GetAsync(weburl).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    energies = JsonConvert.DeserializeObject<List<EnergyViewModel>>(responseData);
                }
                else
                {
                    _logger.Error("EnergyController->GetAllEnergies-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = Energy.ErrorWhileLoadingEnergy });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("EnergyController->GetAllEnergies-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = Energy.ErrorWhileLoadingEnergy });
            }

            return Json(new { isSuccess = true, energies = energies, message = Energy.EnergyDetailsLoadedSuccessfully });
        }

        [HttpPost]
        public async Task<JsonResult> UpdateEnergy([FromBody] EnergyViewModel energyViewModel)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "Energy";

                responseMessage = await client.PutAsJsonAsync(weburl, energyViewModel);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = Energy.EnergyDetailsUpdatedSuccessfully });
                else
                {
                    _logger.Error("EnergyController->UpdateEnergy-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = Energy.ErrorWhileUpdatingEnergyDetails });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("EnergyController->UpdateEnergy-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = Energy.ErrorWhileUpdatingEnergyDetails });
            }
        }

        [HttpPost]
        public async Task<JsonResult> AddEnergy([FromBody] EnergyViewModel energyViewModel)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "Energy";

                responseMessage = await client.PostAsJsonAsync(weburl, energyViewModel);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = Energy.EnergyDetailsAddedSuccessfully });
                else
                {
                    _logger.Error("EnergyController->AddEnergy-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = Energy.ErrorWhileAddingEnergyDetails });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("EnergyController->AddEnergy-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = Energy.ErrorWhileAddingEnergyDetails });
            }
        }

        [HttpDelete]
        public async Task<JsonResult> DeleteEnergy(int energyId)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "Energy?energyId=" + energyId;

                responseMessage = await client.DeleteAsync(weburl);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = Energy.EnergyDeletedSuccessfully });
                else
                {
                    _logger.Error("EnergyController->DeleteEnergy-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = Energy.ErrorWhileAddingEnergyDetails });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("EnergyController->DeleteEnergy-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = Energy.ErrorWhileDeletingEnergy });
            }
        }
    }
}
