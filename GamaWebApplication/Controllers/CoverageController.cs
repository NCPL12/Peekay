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
using GamaWebApplication.Helpers;

namespace GamaWebApplication.Controllers
{
    [SessionTimeout]
    public class CoverageController : Controller
    {
        HttpClient client;
        string url = string.Empty;
        private readonly IConfiguration config;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(CoverageController));

        public CoverageController(IConfiguration configuration)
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

        public JsonResult GetAllCoverages()
        {
            List<CoverageViewModel> coverages = new List<CoverageViewModel>();
            string weburl = url + "Coverage/GetAllCoverages";
            try
            {
                HttpResponseMessage responseMessage = client.GetAsync(weburl).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    coverages = JsonConvert.DeserializeObject<List<CoverageViewModel>>(responseData);
                }
                else
                {
                    _logger.Error("CoverageController->GetAllCoverages-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, companyViewModel = coverages, message = Coverage.ErrorWhileLoadingCoverage });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("CoverageController->GetAllCoverages-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, coverages = coverages, message = Coverage.ErrorWhileLoadingCoverage });
            }

            return Json(new { isSuccess = true, coverages = coverages, message = Coverage.CoverageDetailsLoadedSuccessfully });
        }

        [HttpPost]
        public async Task<JsonResult> UpdateCoverage([FromBody] CoverageViewModel coverageViewModel)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "Coverage";
                UserViewModel userViewModel = Utilities.GetUserDetailsFromUserClaims(HttpContext);
                coverageViewModel.UserId = userViewModel.UserId;

                responseMessage = await client.PutAsJsonAsync(weburl, coverageViewModel);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = Coverage.CoverageDetailsUpdatedSuccessfully });
                else
                {
                    _logger.Error("CoverageController->UpdateCoverage-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false,  message = Coverage.ErrorWhileUpdatingCoverageDetails });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("CoverageController->UpdateCoverage-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = Coverage.ErrorWhileUpdatingCoverageDetails });
            }
        }

        [HttpPost]
        public async Task<JsonResult> AddCoverage([FromBody] CoverageViewModel coverageViewModel)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "Coverage";

                responseMessage = await client.PostAsJsonAsync(weburl, coverageViewModel);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = Coverage.CoverageDetailsAddedSuccessfully });
                else
                {
                    _logger.Error("CoverageController->AddCoverage-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = Coverage.ErrorWhileAddingCoverageDetails });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("CoverageController->AddCoverage-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = Coverage.ErrorWhileAddingCoverageDetails });
            }
        }

        [HttpDelete]
        public async Task<JsonResult> DeleteCoverage(int coverageId)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "Coverage?coverageId=" + coverageId;

                responseMessage = await client.DeleteAsync(weburl);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = Coverage.CoverageDeletedSuccessfully });
                else
                {
                    _logger.Error("CoverageController->DeleteCoverage-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = Coverage.ErrorWhileDeletingCoverage });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("CoverageController->DeleteCoverage-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = Coverage.ErrorWhileDeletingCoverage });
            }
        }
    }
}
