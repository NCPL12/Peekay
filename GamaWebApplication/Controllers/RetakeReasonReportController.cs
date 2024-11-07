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
using System.Threading.Tasks;
using GamaWebApplication.Filters;

namespace GamaWebApplication.Controllers
{
    [SessionTimeout]
    public class RetakeReasonReportController : Controller
    {
        HttpClient client;
        string url = string.Empty;
        private readonly IConfiguration config;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(RetakeReasonReportController));


        public RetakeReasonReportController(IConfiguration configuration)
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

        public JsonResult GetAllRetakeReasonReports(int foundryId, DateTime fromDate, DateTime toDate, int? retakeReasonID)
        {
            List<RetakeReasonReportRowViewModel> allRetakeReasonReports = new List<RetakeReasonReportRowViewModel>();
            UserViewModel userViewModel = Utilities.GetUserDetailsFromUserClaims(HttpContext);
            string weburl = url + "RetakeReasonReport/GetRetakeReasonReports?foundryId=" + foundryId + "&fromDate=" + fromDate.ToString("yyyy/MM/dd") +
                "&toDate=" + toDate.ToString("yyyy/MM/dd") + "&retakeReasonID=" + retakeReasonID + "&userId=" + userViewModel.UserId;
            try
            {
                HttpResponseMessage responseMessage = client.GetAsync(weburl).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    allRetakeReasonReports = JsonConvert.DeserializeObject<List<RetakeReasonReportRowViewModel>>(responseData);
                }
                else
                {
                    _logger.Error("RetakeReasonReportController->GetAllRetakeReasonReports-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = RetakeReasonsReport.ErrorWhileLoadingRetakeReasonsReport });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("RetakeReasonReportController->GetAllRetakeReasonReports-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = RetakeReasonsReport.ErrorWhileLoadingRetakeReasonsReport });
            }

            return Json(new { isSuccess = true, allRetakeReasonReports = allRetakeReasonReports, message = RetakeReasonsReport.RetakeReasonsReportLoadedSuccessfully });
        }
    }
}
