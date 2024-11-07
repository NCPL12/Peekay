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
    public class TechnicianController : Controller
    {
        HttpClient client;
        string url = string.Empty;
        private readonly IConfiguration config;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(TechnicianController));

        public TechnicianController(IConfiguration configuration)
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

        public JsonResult GetAllTechnicians()
        {
            List<TechnicianViewModel> allTechnicians = new List<TechnicianViewModel>();
            string weburl = url + "Technician/GetAllTechnicians";
            try
            {
                HttpResponseMessage responseMessage = client.GetAsync(weburl).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    allTechnicians = JsonConvert.DeserializeObject<List<TechnicianViewModel>>(responseData);
                }
                else
                {
                    _logger.Error("TechnicianController->GetAllTechnicians-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = Technician.ErrorWhileLoadingTechnician });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("TechnicianController->GetAllTechnicians-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = Technician.ErrorWhileLoadingTechnician });
            }

            return Json(new { isSuccess = true, allTechnicians = allTechnicians, message = Technician.TechnicianDetailsLoadedSuccessfully });
        }

        [HttpPost]
        public async Task<JsonResult> UpdateTechnician([FromBody] TechnicianViewModel technicianViewModel)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "Technician";

                responseMessage = await client.PutAsJsonAsync(weburl, technicianViewModel);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = Technician.TechnicianDetailsUpdatedSuccessfully });
                else
                {
                    _logger.Error("TechnicianController->UpdateTechnician-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = Technician.ErrorWhileUpdatingTechnicianDetails });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("TechnicianController->UpdateTechnician-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = Technician.ErrorWhileUpdatingTechnicianDetails });
            }
        }

        [HttpPost]
        public async Task<JsonResult> AddTechnician([FromBody] TechnicianViewModel technicianViewModel)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "Technician";

                responseMessage = await client.PostAsJsonAsync(weburl, technicianViewModel);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = Technician.TechnicianDetailsAddedSuccessfully });
                else
                {
                    _logger.Error("TechnicianController->AddTechnician-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = Technician.ErrorWhileAddingTechnicianDetails });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("TechnicianController->AddTechnician-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = Technician.ErrorWhileAddingTechnicianDetails });
            }
        }

        [HttpDelete]
        public async Task<JsonResult> DeleteTechnician(int technicianId)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "Technician?technicianId=" + technicianId;

                responseMessage = await client.DeleteAsync(weburl);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = Technician.TechnicianDeletedSuccessfully });
                else
                {
                    _logger.Error("TechnicianController->DeleteTechnician-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = Technician.ErrorWhileDeletingTechnician });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("TechnicianController->DeleteTechnician-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = Technician.ErrorWhileDeletingTechnician });
            }
        }
    }
}
