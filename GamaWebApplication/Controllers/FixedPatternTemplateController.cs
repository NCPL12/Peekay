using Gama_Model.ViewModel;
using Gama_Utilities.Resources;
using Gama_Utilities.Utility;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using GamaWebApplication.Filters;

namespace GamaWebApplication.Controllers
{
    [SessionTimeout]
    public class FixedPatternTemplateController : Controller
    {
        HttpClient client;
        string url = string.Empty;
        private readonly IConfiguration config;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(FixedPatternTemplateController));

        public FixedPatternTemplateController(IConfiguration configuration)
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

        public JsonResult GetAllFixedPatternTemplates(int fixedPatternId)
        {
            List<FixedPatternTemplateViewModel> fixedPatternTemplates = new List<FixedPatternTemplateViewModel>();
            string weburl = url + "FixedPatternTemplate/GetAllFixedPatternTemplates?fixedPatternId=" + fixedPatternId;
            try
            {
                HttpResponseMessage responseMessage = client.GetAsync(weburl).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    fixedPatternTemplates = JsonConvert.DeserializeObject<List<FixedPatternTemplateViewModel>>(responseData);
                }
                else
                {
                    _logger.Error("FixedPatternTemplateController->GetAllFixedPatterns-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = FixedPatternTemplate.ErrorWhileLoadingFixedPatternTemplate });
                }
            }
            catch (System.Net.Sockets.SocketException ex)
            {
                _logger.Error("FixedPatternTemplateController->GetAllFixedPatterns-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = FixedPatternTemplate.ErrorWhileLoadingFixedPatternTemplate });
            }

            return Json(new { isSuccess = true, fixedPatternTemplates = fixedPatternTemplates, message = FixedPatternTemplate.FixedPatternTemplateDetailsLoadedSuccessfully });
        }

        [HttpPost]
        public async Task<JsonResult> UpdateFixedPatternTemplate([FromBody] FixedPatternTemplateViewModel fixedPatternTemplateViewModel)
        {
            try
            {
                List<FPTemplateRowViewModel> fPTemplateRows = new List<FPTemplateRowViewModel>();

                HttpResponseMessage responseMessage;
                string weburl = url + "FixedPatternTemplate";
                responseMessage = await client.PutAsJsonAsync(weburl, fixedPatternTemplateViewModel);

                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    fPTemplateRows = JsonConvert.DeserializeObject<List<FPTemplateRowViewModel>>(responseData);

                    return Json(new { isSuccess = true, fPTemplateRows = fPTemplateRows, message = FixedPatternTemplate.FixedPatternTemplateDetailsUpdatedSuccessfully });
                }
                else
                {
                    _logger.Error("FixedPatternTemplateController->UpdateFixedPattern-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = FixedPatternTemplate.ErrorWhileUpdatingFixedPatternTemplateDetails });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("FixedPatternTemplateController->UpdateFixedPattern-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = FixedPatternTemplate.ErrorWhileUpdatingFixedPatternTemplateDetails });
            }
        }

        [HttpPost]
        public async Task<JsonResult> AddFixedPatternTemplate([FromBody] FixedPatternTemplateViewModel fixedPatternTemplateViewModel)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "FixedPatternTemplate";

                responseMessage = await client.PostAsJsonAsync(weburl, fixedPatternTemplateViewModel);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = FixedPatternTemplate.FixedPatternTemplateDetailsAddedSuccessfully });
                else
                {
                    _logger.Error("FixedPatternTemplateController->AddFixedPatternTemplate-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = FixedPatternTemplate.ErrorWhileAddingFixedPatternTemplateDetails });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("FixedPatternTemplateController->AddFixedPatternTemplate-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = FixedPatternTemplate.ErrorWhileAddingFixedPatternTemplateDetails });
            }
        }

        [HttpDelete]
        public async Task<JsonResult> DeleteFixedPattern(int fixedPatternTemplateId)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "FixedPatternTemplate?fixedPatternId=" + fixedPatternTemplateId;

                responseMessage = await client.DeleteAsync(weburl);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = FixedPatternTemplate.FixedPatternTemplateDeletedSuccessfully });
                else
                {
                    _logger.Error("FilmTransactionController->DeleteFixedPattern-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = FixedPatternTemplate.ErrorWhileDeletingFixedPatternTemplate });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("FixedPatternTemplateController->DeleteFixedPattern-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = FixedPatternTemplate.ErrorWhileDeletingFixedPatternTemplate });
            }
        }

        [HttpPost]
        public JsonResult UpdateEnergyWiseArea([FromBody] List<FPTemplateRowViewModel> fpTemplateRows)
        {
            var dynamicEnergyWiseAreas = new List<dynamic>();
            string totalArea = string.Empty;

            #region # Get all energies
            List<EnergyViewModel> allEnergies = new List<EnergyViewModel>();
            string weburlEnergies = url + "Energy/GetAllEnergies";
            try
            {
                HttpResponseMessage responseMessageEnegries = client.GetAsync(weburlEnergies).Result;
                if (responseMessageEnegries.IsSuccessStatusCode)
                {
                    var responseEnergyData = responseMessageEnegries.Content.ReadAsStringAsync().Result;
                    allEnergies = JsonConvert.DeserializeObject<List<EnergyViewModel>>(responseEnergyData);
                }

                dynamic expando = new ExpandoObject();
                var dynamicDict = expando as IDictionary<string, object>;

                int counter = 0;
                dynamicDict.Add(counter.ToString(), "Isotope");
                foreach (var row in allEnergies)
                {
                    counter++;
                    dynamicDict.Add(counter.ToString(), row.Name);
                }
                dynamicEnergyWiseAreas.Add(dynamicDict);

                expando = new ExpandoObject();
                dynamicDict = expando as IDictionary<string, object>;
                counter = 0;

                dynamicDict.Add(counter.ToString(), "Sq. Inches");
                foreach (var row in allEnergies)
                {
                    counter++;
                    dynamicDict.Add(counter.ToString(), fpTemplateRows
                                   .Where(p => p.EnergyID == row.ID)
                                    .Sum(p => p.FilmSize.Area * p.FilmCount));
                }
                dynamicEnergyWiseAreas.Add(dynamicDict);

                totalArea = (fpTemplateRows == null ? 0 :
                            fpTemplateRows
                            .Sum(p => (p.FilmSize == null ? 0 : p.FilmSize.Area * p.FilmCount)))
                            .ToString() + " Sq. Inches";
            }
            catch (Exception ex)
            {
                _logger.Error("FixedPatternTemplateController->UpdateEnergyWiseArea-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = FixedPatternTemplate.ErrorWhileLoadingEnergyWiseArea });
            }

            return Json(new { isSuccess = true, energyWiseAreas = dynamicEnergyWiseAreas, totalArea = totalArea, message = FixedPatternTemplate.EnergyWiseAreaLoadedSuccessfully });

            #endregion
        }

        public JsonResult GetFPTemplateRowsForCoverage(int fixedPatternId, int coverageId)
        {
            List<FPTemplateRowViewModel> fpTemplateRows = new List<FPTemplateRowViewModel>();
            string weburl = url + string.Format("FixedPatternTemplate/GetFPTemplateRowsForCoverage?fixedPatternId={0}&coverageId={1}", fixedPatternId, coverageId);
            try
            {
                HttpResponseMessage responseMessage = client.GetAsync(weburl).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    fpTemplateRows = JsonConvert.DeserializeObject<List<FPTemplateRowViewModel>>(responseData);
                }
                else
                {
                    _logger.Error("FixedPatternTemplateController->GetFPTemplateRowsForCoverage-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = FixedPatternTemplate.ErrorWhileLoadingFixedPatternTemplate });
                }
            }
            catch (System.Net.Sockets.SocketException ex)
            {
                _logger.Error("FixedPatternTemplateController->GetFPTemplateRowsForCoverage-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = FixedPatternTemplate.ErrorWhileLoadingFixedPatternTemplate });
            }

            return Json(new { isSuccess = true, fpTemplateRows = fpTemplateRows, message = FixedPatternTemplate.FixedPatternTemplateDetailsLoadedSuccessfully });
        }
    }
}
