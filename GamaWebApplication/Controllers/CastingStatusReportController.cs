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
using System.Threading.Tasks;
using GamaWebApplication.Filters;

namespace GamaWebApplication.Controllers
{
    [SessionTimeout]
    public class CastingStatusReportController : Controller
    {
        HttpClient client;
        string url = string.Empty;
        private readonly IConfiguration config;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(CastingStatusReportController));

        public CastingStatusReportController(IConfiguration configuration)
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

        public JsonResult GetCastingStatusReport(int foundryId, DateTime fromDate, DateTime toDate, string rtNo = "", string heatNo = "", string fpNo = "", int? coverageId = -1)
        {
            List<RTStatusReportRowViewModel> rtStatusReportRows = new List<RTStatusReportRowViewModel>();

            string weburl = url + string.Format("CastingStatusReport/GetRTStatus?foundryId={0}&fromDate={1}&toDate={2}&rtNo={3}&heatNo={4}&fpNo={5}&coverageId={6}", foundryId,
                fromDate.ToString("yyyy/MM/dd"), toDate.ToString("yyyy/MM/dd"), rtNo, heatNo, fpNo, coverageId);
            try
            {
                HttpResponseMessage responseMessage = client.GetAsync(weburl).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    rtStatusReportRows = JsonConvert.DeserializeObject<List<RTStatusReportRowViewModel>>(responseData);
                }
            }
            catch (Exception ex)
            {
                _logger.Error("CastingStatusReportController->GetCastingStatusReport-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, rtStatusReportRows = rtStatusReportRows, message = CastingStatusReport.ErrorWhileLoadingCastingStatusReport });
            }

            return Json(new { isSuccess = true, rtStatusReportRows = rtStatusReportRows, message = CastingStatusReport.CastingStatusReportLoadedSuccessfully });
        }
    }
}
