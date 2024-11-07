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
using System.Threading.Tasks;
using GamaWebApplication.Filters;

namespace GamaWebApplication.Controllers
{
    [SessionTimeout]
    public class FinalRadiographyReportController : Controller
    {
        HttpClient client;
        string url = string.Empty;
        private readonly IConfiguration config;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(FinalRadiographyReportController));

        public FinalRadiographyReportController(IConfiguration configuration)
        {
            config = configuration;
            url = config.GetSection("WebAPIUrl").Value;

            client = new HttpClient();
            client.BaseAddress = new Uri(url);
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        public JsonResult GetFinalRTReport(string rtNo)
        {
            FinalRTReportViewModel finalRGReport = new FinalRTReportViewModel();

            string weburl = url + string.Format("RGReport/GetFinalRTReport?rtNo={0}&filter={1}", rtNo, "False");

            try
            {
                HttpResponseMessage responseMessage = client.GetAsync(weburl).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    finalRGReport = JsonConvert.DeserializeObject<FinalRTReportViewModel>(responseData);
                }
                else
                {
                    _logger.Error("EnterRadiographyReportController->GetNewEmptyRGReport-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = RadiographyReport.ErrorWhileLoadingRadiographyReport });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("EnterRadiographyReportController->GetNewEmptyRGReport-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = RadiographyReport.ErrorWhileLoadingRadiographyReport });
            }
            return Json(new { isSuccess = true, finalRGReport = finalRGReport, message = RadiographyReport.RadiographyReportDetailsLoadedSuccessfully });
        }

        /// <summary>
        /// Update Energywise area grid if there is any change in the row
        /// </summary>
        /// <param name="rgReportRows"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult UpdateEnergyWiseArea([FromBody] List<FinalRTReportRowViewModel> rgReportRows)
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
            }
            catch (Exception ex)
            {
                _logger.Error("EnterRadiographyReportController->UpdateEnergyWiseArea-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = EnterRadiographyReport.ErrorWhileLoadingEnergyWiseArea });
            }
            #endregion

            try
            {
                if (rgReportRows != null && rgReportRows.Count > 0)
                {
                    dynamic expando = new ExpandoObject();
                    var dynamicDict = expando as IDictionary<string, object>;

                    int counter = 0;
                    dynamicDict.Add(counter.ToString(), "Film Count");
                    dynamicDict.Add((++counter).ToString(), "Isotope");
                    foreach (var row in allEnergies)
                    {
                        counter++;
                        dynamicDict.Add(counter.ToString(), row.Name);
                    }
                    dynamicEnergyWiseAreas.Add(dynamicDict);

                    expando = new ExpandoObject();
                    dynamicDict = expando as IDictionary<string, object>;
                    counter = 0;

                    dynamicDict.Add(counter.ToString(), "First Film");
                    dynamicDict.Add(((++counter)).ToString(), "Sq. Inches");
                    foreach (var row in allEnergies)
                    {
                        counter++;
                        dynamicDict.Add(counter.ToString(), rgReportRows
                            .Where(p => p.EnergyID == row.ID &&
                                        p.RemarkText != "RETAKE")
                            //30-Jun-12 - Roopesh added this to ensure that retake areas are not included
                            .Sum(p => (GetFilmArea(p.FilmSizeID)) * 1));
                    }
                    dynamicEnergyWiseAreas.Add(dynamicDict);

                    expando = new ExpandoObject();
                    dynamicDict = expando as IDictionary<string, object>;
                    counter = 0;

                    dynamicDict.Add(counter.ToString(), "Additional Film");
                    dynamicDict.Add(((++counter)).ToString(), "Sq. Inches");
                    foreach (var row in allEnergies)
                    {
                        counter++;
                        dynamicDict.Add(counter.ToString(), rgReportRows
                            .Where(p => p.EnergyID == row.ID &&
                                        p.RemarkText != "RETAKE")
                            //30-Jun-12 - Roopesh added this to ensure that retake areas are not included
                            .Sum(p => (GetFilmArea(p.FilmSizeID)) * (p.FilmCount > 1 ? (p.FilmCount - 1) : 0)));
                    }
                    dynamicEnergyWiseAreas.Add(dynamicDict);

                    totalArea = (rgReportRows == null
                                ? 0
                                : rgReportRows
                                      .Where(p => p.RemarkText != "RETAKE")
                                      .Sum(p => (p.FilmSize == null ? 0 : (GetFilmArea(p.FilmSizeID)) * p.FilmCount)))
                               .ToString() + " Sq. Inches";
                }
            }
            catch (Exception ex)
            {
                _logger.Error("EnterRadiographyReportController->UpdateEnergyWiseArea-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = EnterRadiographyReport.ErrorWhileLoadingEnergyWiseArea });
            }

            return Json(new { isSuccess = true, energyWiseAreas = dynamicEnergyWiseAreas, totalArea = totalArea, message = EnterRadiographyReport.EnergyWiseAreaLoadedSuccessfully });
        }

        /// <summary>
        /// Get the total film area based on file size Id
        /// </summary>
        /// <param name="filmSizeID"></param>
        /// <returns></returns>
        public float GetFilmArea(int filmSizeID)
        {
            List<FilmSizeViewModel> allFilmSizes = GetAllFilmSizes();

            if (allFilmSizes != null && allFilmSizes.Count > 0)
            {
                FilmSizeViewModel filmSize = allFilmSizes.Where(f => f.ID == filmSizeID).FirstOrDefault();
                return filmSize.Area;
            }

            return float.MinValue;
        }

        /// <summary>
        /// Get all the film sizes
        /// </summary>
        /// <returns></returns>

        public List<FilmSizeViewModel> GetAllFilmSizes()
        {
            List<FilmSizeViewModel> allFilmSizes = new List<FilmSizeViewModel>();
            string weburl = url + "FilmSize/GetAllFilmSizes";
            try
            {
                HttpResponseMessage responseMessage = client.GetAsync(weburl).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    allFilmSizes = JsonConvert.DeserializeObject<List<FilmSizeViewModel>>(responseData);
                }
                else
                {
                    _logger.Error("EnterRadiographyReport->GetAllFilmSizes-> Exception : " + responseMessage.ReasonPhrase);
                    return allFilmSizes;
                }
            }
            catch (Exception ex)
            {
                _logger.Error("EnterRadiographyReport->GetAllFilmSizes-> Exception : " + Logging.GetFullException(ex));
                return allFilmSizes;
            }

            return allFilmSizes;
        }
    }
}
