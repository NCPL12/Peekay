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
    public class FilmStockReportController : Controller
    {
        HttpClient client;
        string url = string.Empty;
        private readonly IConfiguration config;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(FilmStockReportController));

        public FilmStockReportController(IConfiguration configuration)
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

        public JsonResult GetAllFilmStockReports(int foundryId, DateTime fromDate, DateTime toDate)
        {
            List<FilmStockReportRowViewModel> filmStockReportRows = new List<FilmStockReportRowViewModel>();
            string weburl = url + "FilmStockReport/GetFilmStockReport?foundryId=" + foundryId + "&fromDate=" + fromDate.ToString("yyyy/MM/dd") + "&toDate=" + toDate.ToString("yyyy/MM/dd");
            try
            {
                HttpResponseMessage responseMessage = client.GetAsync(weburl).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    filmStockReportRows = JsonConvert.DeserializeObject<List<FilmStockReportRowViewModel>>(responseData);
                }
                else
                {
                    _logger.Error("FilmStockReportController->GetAllFilmStockReports-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = FilmStockReport.ErrorWhileLoadingFilmStockReport });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("FilmStockReportController->GetAllFilmStockReports-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = FilmStockReport.ErrorWhileLoadingFilmStockReport });
            }

            return Json(new { isSuccess = true, filmStockReportRows = filmStockReportRows, message = FilmStockReport.FilmStockReportLoadedSuccessfully });
        }
    }
}
