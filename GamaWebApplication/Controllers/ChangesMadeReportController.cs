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
    public class ChangesMadeReportController : Controller
    {
        HttpClient client;
        string url = string.Empty;
        private readonly IConfiguration config;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(ChangesMadeReportController));

        public ChangesMadeReportController(IConfiguration configuration)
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

        public JsonResult GetAllChangesReports(int foundryId, DateTime fromDate, DateTime toDate)
        {
            List<ChangeViewModel> changesReportRows = new List<ChangeViewModel>();
            string weburl = url + string.Format("Change/GetAllChanges?foundryId={0}&fromDate={1}&toDate={2}", foundryId, fromDate.ToString("yyyy/MM/dd"), toDate.ToString("yyyy/MM/dd"));
            try
            {
                HttpResponseMessage responseMessage = client.GetAsync(weburl).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    changesReportRows = JsonConvert.DeserializeObject<List<ChangeViewModel>>(responseData);
                }
            }
            catch (Exception ex)
            {
                _logger.Error("ChangesMadeReportController->GetAllChangesReports-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, changesReportRows = changesReportRows, message = ChangesMadeReport.ErrorWhileLoadingChangesMadeReport });
            }
            return Json(new { isSuccess = true, changesReportRows = changesReportRows, message = ChangesMadeReport.ChangesMadeReportLoadedSuccessfully });
        }
    }
}
