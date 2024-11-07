using Gama_Model.ViewModel;
using Gama_Utilities.Resources;
using Gama_Utilities.Utility;
using GamaWebApplication.Helpers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using GamaWebApplication.Filters;

namespace GamaWebApplication.Controllers
{
    [SessionTimeout]
    public class EnterRadiographyReportController : Controller
    {
        HttpClient client;
        string url = string.Empty;
        private readonly IConfiguration config;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(RadiographyReportsController));
        private IWebHostEnvironment _hostEnvironment;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="configuration"></param>
        public EnterRadiographyReportController(IConfiguration configuration, IWebHostEnvironment environment)
        {
            config = configuration;
            url = config.GetSection("WebAPIUrl").Value;

            client = new HttpClient();
            client.BaseAddress = new Uri(url);
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            _hostEnvironment = environment;
        }

        /// <summary>
        /// Update report
        /// </summary>
        /// <param name="rgReportViewModel"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> UpdateRGReport([FromBody] RGReportViewModel rgReportViewModel)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "RGReport";

                responseMessage = await client.PutAsJsonAsync(weburl, rgReportViewModel);

                if (responseMessage.IsSuccessStatusCode)
                {
                    //UpdatedStatus();
                    return Json(new { isSuccess = true, message = RadiographyReport.RadiographyReportDetailsUpdatedSuccessfully });
                }
                else
                {
                    _logger.Error("EnterRadiographyReport->UpdateRGReport-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = RadiographyReport.ErrorWhileUpdatingRadiographyReportDetails });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("EnterRadiographyReport->UpdateRGReport-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = RadiographyReport.ErrorWhileUpdatingRadiographyReportDetails });
            }
        }

        /// <summary>
        /// Get all shifts
        /// </summary>
        /// <returns></returns>
        public JsonResult GetAllShifts()
        {
            List<ShiftViewModel> shifts = new List<ShiftViewModel>();
            string weburl = url + "Shift/GetAllShifts";
            try
            {
                HttpResponseMessage responseMessage = client.GetAsync(weburl).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    shifts = JsonConvert.DeserializeObject<List<ShiftViewModel>>(responseData);
                }
                else
                {
                    _logger.Error("EnterRadiographyReport->GetAllShifts-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = RadiographyReport.ErrorWhileLoadingShifts });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("EnterRadiographyReport->GetAllShifts-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = RadiographyReport.ErrorWhileLoadingShifts });
            }

            return Json(new { isSuccess = true, allShifts = shifts, message = RadiographyReport.ShiftsDetailsLoadedSuccessfully });
        }

        /// <summary>
        /// Get all remarks
        /// </summary>
        /// <returns></returns>
        public JsonResult GetAllRemarks()
        {
            List<RemarkViewModel> remarks = new List<RemarkViewModel>();
            string weburl = url + "Remark/GetAllRemarks";
            try
            {
                HttpResponseMessage responseMessage = client.GetAsync(weburl).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    remarks = JsonConvert.DeserializeObject<List<RemarkViewModel>>(responseData);
                }
                else
                {
                    _logger.Error("EnterRadiographyReport->GetAllEnergies-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = RadiographyReport.ErrorWhileLoadingRemarks });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("EnterRadiographyReport->GetAllRemarks-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = RadiographyReport.ErrorWhileLoadingRemarks });
            }

            return Json(new { isSuccess = true, allRemarks = remarks, message = RadiographyReport.RemarkDetailsLoadedSuccessfully });
        }

        /// <summary>
        /// Get all techniques
        /// </summary>
        /// <returns></returns>
        public JsonResult GetAllTechniques()
        {
            List<TechniqueViewModel> techniques = new List<TechniqueViewModel>();
            string weburl = url + "RGReport/GetAllTechniques";
            try
            {
                HttpResponseMessage responseMessage = client.GetAsync(weburl).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    techniques = JsonConvert.DeserializeObject<List<TechniqueViewModel>>(responseData);
                }
                else
                {
                    _logger.Error("EnterRadiographyReport->GetAllTechniques-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = RadiographyReport.ErrorWhileLoadingTechniques });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("EnterRadiographyReport->GetAllTechniques-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = RadiographyReport.ErrorWhileLoadingTechniques });
            }

            return Json(new { isSuccess = true, allTechniques = techniques, message = RadiographyReport.TechniquesDetailsLoadedSuccessfully });
        }

        /// <summary>
        /// Get report details when Fetch or create button is clicked
        /// </summary>
        /// <param name="strFPNo"></param>
        /// <param name="strCoverage"></param>
        /// <param name="rtNo"></param>
        /// <param name="isDirectlyReshoot"></param>
        /// <returns></returns>

        public JsonResult GetNewRGReport(string strFPNo, string strCoverage, string rtNo, bool isDirectlyReshoot)
        {
            RGReportViewModel rgReportViewModel = new RGReportViewModel();
            UserViewModel userViewModel = Utilities.GetUserDetailsFromUserClaims(HttpContext);

            string weburl = url + string.Format("RGReport/GetNewRGReport?strFPNo={0}&strCoverage={1}&rtNo={2}&isDirectlyReshoot={3}&userId={4}",
                strFPNo, strCoverage.Replace("&", "%26").Replace("+", "%2B"), rtNo, isDirectlyReshoot, userViewModel.UserId);
            try
            {
                HttpResponseMessage responseMessage = client.GetAsync(weburl).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    if (!string.IsNullOrEmpty(responseData))
                    {
                        rgReportViewModel = JsonConvert.DeserializeObject<RGReportViewModel>(responseData);
                        if (rgReportViewModel != null)
                        {
                            rgReportViewModel = UpdatedStatus(rgReportViewModel);
                        }
                        else
                        {
                            return Json(new { isSuccess = false, rgReport = rgReportViewModel, message = RadiographyReport.ErrorWhileLoadingRadiographyReport });
                        }
                    }
                    else
                    {
                        _logger.Error("EnterRadiographyReportController->GetNewRGReport-> Exception : " + responseMessage.ReasonPhrase);
                        return Json(new { isSuccess = false, rgReport = rgReportViewModel, message = EnterRadiographyReport.WrongInputOrRTNoAlreadyCompleted });
                    }
                }
                else
                {
                    _logger.Error("EnterRadiographyReportController->GetNewRGReport-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = RadiographyReport.ErrorWhileLoadingRadiographyReport });
                }
            }
            catch (System.Net.Sockets.SocketException ex)
            {
                _logger.Error("EnterRadiographyReportController->GetNewRGReport-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = RadiographyReport.ErrorWhileLoadingRadiographyReport });
            }

            return Json(new { isSuccess = true, rgReport = rgReportViewModel, message = RadiographyReport.RadiographyReportDetailsLoadedSuccessfully });
        }

        /// <summary>
        /// Get report details based on the report ID.
        /// </summary>
        /// <param name="rgReportId"></param>
        /// <returns></returns>
        public JsonResult GetNewEmptyRGReport(int rgReportId)
        {
            RGReportViewModel rgReportViewModel = new RGReportViewModel();
            if (rgReportId > 0)
            {
                string weburl = url + string.Format("RGReport/GetRGReport?rgReportId={0}", rgReportId);
                try
                {
                    HttpResponseMessage responseMessage = client.GetAsync(weburl).Result;
                    if (responseMessage.IsSuccessStatusCode)
                    {
                        var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                        rgReportViewModel = JsonConvert.DeserializeObject<RGReportViewModel>(responseData);
                        rgReportViewModel = UpdatedStatus(rgReportViewModel);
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
            }
            else
            {
                rgReportViewModel.DateOfTest = DateTime.Now;
                rgReportViewModel.ReportDate = DateTime.Now;
            }
            return Json(new { isSuccess = true, rgReport = rgReportViewModel, message = RadiographyReport.RadiographyReportDetailsLoadedSuccessfully });
        }

        /// <summary>
        /// Update Energywise area grid if there is any change in the row
        /// </summary>
        /// <param name="rgReportRows"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult UpdateEnergyWiseArea([FromBody] List<RGReportRowViewModel> rgReportRows)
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
        /// Update report status if the status is 2
        /// </summary>
        /// <param name="rgReportViewModel"></param>
        /// <returns></returns>
        public RGReportViewModel UpdatedStatus(RGReportViewModel rgReportViewModel)
        {
            try
            {
                if (rgReportViewModel != null)
                {
                    if (rgReportViewModel.StatusID == 2)
                    {
                        if (rgReportViewModel.RGReportRows.SelectMany(p => p.Classifications).Count() > 0)
                            rgReportViewModel.StatusText = "CASTING ACCEPTABLE AS PER LEVEL " + rgReportViewModel.RGReportRows.SelectMany(p => p.Classifications.Split(',')).Where(m => !string.IsNullOrEmpty(m)).Select(int.Parse).Max();
                        else
                            rgReportViewModel.StatusText = "CASTING ACCEPTABLE AS PER LEVEL 1";
                    }
                    else
                    {
                        rgReportViewModel.StatusText = rgReportViewModel.Status.Status;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Error("EnterRadiographyReportController->UpdatedStatus-> Exception : " + Logging.GetFullException(ex));
            }

            return rgReportViewModel;
        }

        /// <summary>
        /// Update source and source size based on Energy from all the rows
        /// </summary>
        /// <param name="rgReportViewModel"></param>
        /// <returns></returns>
        public JsonResult UpdateSourceBasedOnEnergy([FromBody] RGReportViewModel rgReportViewModel)
        {
            try
            {
                if (rgReportViewModel != null && (rgReportViewModel.ReshootNo < 1 || rgReportViewModel.IsFilmSizeInCms == true) && rgReportViewModel.RGReportRows != null)
                {
                    List<RGReportRowViewModel> rgReportRows = new List<RGReportRowViewModel>();
                    rgReportRows = rgReportViewModel.RGReportRows.ToList();

                    if (rgReportViewModel.Added?.Any() == true || rgReportViewModel.Changed?.Any() == true || rgReportViewModel.Deleted?.Any() == true)
                    {
                        if (rgReportViewModel.Added?.Any() == true)
                        {
                            rgReportRows.AddRange(rgReportViewModel.Added);
                        }

                        if (rgReportViewModel.Deleted?.Any() == true)
                        {
                            foreach (RGReportRowViewModel rgR in rgReportViewModel.Deleted)
                            {
                                rgReportRows.Remove(rgR);
                            }
                        }

                        if (rgReportViewModel.Changed?.Any() == true)
                        {
                            foreach (RGReportRowViewModel rgR in rgReportViewModel.Changed)
                            {
                                if (rgReportRows.Where(r => r.ID == rgR.ID).FirstOrDefault() != null)
                                    rgReportRows.Where(r => r.ID == rgR.ID).FirstOrDefault().EnergyID = rgR.EnergyID;
                            }
                        }
                    }

                    if (rgReportRows.Select(o => o.EnergyID).Distinct().Count() == 1)
                    {
                        if (rgReportRows.FirstOrDefault().EnergyID == 1)
                        {
                            rgReportViewModel.Source = "Co 60";
                            rgReportViewModel.SourceSize = "3.2 mm x 3.5 mm";

                            rgReportViewModel.LeadScreen = "0.25mm"; //Default for Leadscreen changed as per NEW requirements shared on 05-May-22.
                            rgReportViewModel.LeadScreenBack = "0.25mm"; //Default for Leadscreen changed as per NEW requirements shared on 05-May-2
                        }
                        else
                        {
                            rgReportViewModel.Source = "Ir 192";
                            rgReportViewModel.SourceSize = "2.7 mm x 1.2 mm";

                            rgReportViewModel.LeadScreen = "0.125mm"; //Default for Leadscreen changed as per NEW requirements shared on 05-May-22.
                            rgReportViewModel.LeadScreenBack = "0.25mm"; //Default for Leadscreen changed as per NEW requirements shared on 05-May-22.
                        }
                    }
                    else
                    {
                        rgReportViewModel.Source = "Co 60/Ir 192";
                        rgReportViewModel.SourceSize = "3.2 mm x 3.5 mm/2.7 mm x 1.2 mm";

                        rgReportViewModel.LeadScreen = "0.25mm/0.125mm"; //Default for Leadscreen changed as per NEW requirements shared on 05-May-22.
                        rgReportViewModel.LeadScreenBack = "0.25mm/0.25mm"; //Default for Leadscreen changed as per NEW requirements shared on 05-May-22.
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Error("EnterRadiographyReportController->UpdateSourceBasedOnEnergy-> Exception : " + Logging.GetFullException(ex));
            }

            return Json(new { isSuccess = true, rgReportViewModel = rgReportViewModel, message = EnterRadiographyReport.SourceOnEnergyUpdatedSuccessfully });
        }

        /// <summary>
        /// Get end customer list to show in auto complete textbox
        /// </summary>
        /// <returns></returns>
        public JsonResult GetEndCustomerNames()
        {
            List<string> endCustomerNames = new List<string>();
            UserViewModel userViewModel = Utilities.GetUserDetailsFromUserClaims(HttpContext);
            string weburl = url + "RGReport/GetEndCustomerNames?userId=" + userViewModel.UserId;
            try
            {
                HttpResponseMessage responseMessage = client.GetAsync(weburl).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    endCustomerNames = JsonConvert.DeserializeObject<List<string>>(responseData);
                }
                else
                {
                    _logger.Error("EnterRadiographyReport->GetEndCustomerNames-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = EnterRadiographyReport.ErrorWhileLoadingEndCustomerNames });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("EnterRadiographyReport->GetEndCustomerNames-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = EnterRadiographyReport.ErrorWhileLoadingEndCustomerNames });
            }

            return Json(new { isSuccess = true, endCustomerNames = endCustomerNames, message = EnterRadiographyReport.EndCustomerNamesLoadedSuccessfully });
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
        /// Get all the report row types
        /// </summary>
        /// <returns></returns>
        public JsonResult GetAllRGReportRowTypes()
        {
            List<RGReportRowTypeViewModel> reportRowTypes = new List<RGReportRowTypeViewModel>();
            string weburl = url + "RGReportRowType/GetAllRGReportRowTypes";
            try
            {
                HttpResponseMessage responseMessage = client.GetAsync(weburl).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    reportRowTypes = JsonConvert.DeserializeObject<List<RGReportRowTypeViewModel>>(responseData);
                }
                else
                {
                    _logger.Error("EnterRadiographyReport->GetAllRGReportRowTypes-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = EnterRadiographyReport.ErrorWhileLoadingReportRowType });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("EnterRadiographyReport->GetAllRGReportRowTypes-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = EnterRadiographyReport.ErrorWhileLoadingReportRowType });
            }

            return Json(new { isSuccess = true, allReportRowTypes = reportRowTypes, message = EnterRadiographyReport.ReportRowTypeLoadedSuccessfully });
        }

        /// <summary>
        /// Update Evaluation As Per text based on Thickness
        /// </summary>
        /// <param name="rgReportViewModel"></param>
        /// <returns></returns>
        public JsonResult UpdateEvaluationAsPer([FromBody] RGReportViewModel rgReportViewModel)
        {
            try
            {
                if (rgReportViewModel != null)
                {
                    if (rgReportViewModel.RGReportRows == null)
                        rgReportViewModel.EvaluationAsPer = string.Empty;
                    else
                    {
                        try
                        {
                            List<RGReportRowViewModel> rgReportRows = new List<RGReportRowViewModel>();
                            rgReportRows = rgReportViewModel.RGReportRows.ToList();

                            if (rgReportViewModel.Added?.Any() == true || rgReportViewModel.Changed?.Any() == true || rgReportViewModel.Deleted?.Any() == true)
                            {
                                if (rgReportViewModel.Added?.Any() == true)
                                {
                                    rgReportRows.AddRange(rgReportViewModel.Added);
                                }

                                if (rgReportViewModel.Deleted?.Any() == true)
                                {
                                    foreach (RGReportRowViewModel rgR in rgReportViewModel.Deleted)
                                    {
                                        rgReportRows.Remove(rgReportRows.Where(r => r.ID == rgR.ID).FirstOrDefault());
                                    }
                                }

                                if (rgReportViewModel.Changed?.Any() == true)
                                {
                                    foreach (RGReportRowViewModel rgR in rgReportViewModel.Changed)
                                    {
                                        if (rgReportRows.Where(r => r.ID == rgR.ID).FirstOrDefault() != null)
                                            rgReportRows.Where(r => r.ID == rgR.ID).FirstOrDefault().ThicknessRange = rgR.ThicknessRange;
                                    }
                                }
                            }

                            int range1 = 0, range2 = 0, range3 = 0;

                            foreach (var row in rgReportRows)
                            {
                                if (row.ThicknessRange != null)
                                {
                                    var thicknessValue = Convert.ToInt32(row.ThicknessRange.Split('-').ToList().Select(k => int.Parse(k.Trim())).Max());
                                    if (thicknessValue >= 0 && thicknessValue <= 50)
                                        range1++;
                                    if (thicknessValue >= 51 && thicknessValue <= 114)
                                        range2++;
                                    if (thicknessValue >= 115 && thicknessValue <= 305)
                                        range3++;
                                }
                            }


                            var eval = "ASTM";
                            if (range1 > 0)
                                eval = eval + " E446";
                            if (range2 > 0)
                                eval = eval == "ASTM" ? eval + " E186" : eval + " / E186 ";
                            if (range3 > 0)
                                eval = eval == "ASTM" ? eval + " E280" : eval + " / E280 ";

                            rgReportViewModel.EvaluationAsPer = eval == "ASTM" ? string.Empty : eval;
                        }
                        catch
                        {
                            rgReportViewModel.EvaluationAsPer = string.Empty;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Error("EnterRadiographyReport->UpdateEvaluationAsPer-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, rgReportViewModel = rgReportViewModel, message = EnterRadiographyReport.ErrorWhileUpdatingEvaluationAsPer });
            }

            return Json(new { isSuccess = true, rgReportViewModel = rgReportViewModel, message = EnterRadiographyReport.EvaluationAsPerUpdatedSuccessfully });
        }

        /// <summary>
        /// Validate before updating the report
        /// </summary>
        /// <param name="rgReportViewModel"></param>
        /// <returns></returns>
        public JsonResult ValidateBeforeUpdatingTheReport([FromBody] RGReportViewModel rgReportViewModel)
        {
            string saveMessage = string.Empty;
            bool isRowDeleted = false;
            try
            {
                if (rgReportViewModel != null)
                {
                    if (rgReportViewModel.RGReportRows == null)
                        return Json(new { isSuccess = true, rgReportViewModel = rgReportViewModel, message = EnterRadiographyReport.EvaluationAsPerUpdatedSuccessfully });
                    else
                    {
                        try
                        {
                            List<RGReportRowViewModel> rgReportRows = new List<RGReportRowViewModel>();
                            rgReportRows = rgReportViewModel.RGReportRows.ToList();

                            if (rgReportViewModel.Added?.Any() == true || rgReportViewModel.Changed?.Any() == true || rgReportViewModel.Deleted?.Any() == true)
                            {
                                if (rgReportViewModel.Added?.Any() == true)
                                {
                                    rgReportRows.AddRange(rgReportViewModel.Added);
                                }

                                if (rgReportViewModel.Deleted?.Any() == true)
                                {
                                    foreach (RGReportRowViewModel rgR in rgReportViewModel.Deleted)
                                    {
                                        rgReportRows.Remove(rgReportRows.Where(r => r.ID == rgR.ID).FirstOrDefault());
                                    }

                                    isRowDeleted = true;
                                }

                                if (rgReportViewModel.Changed?.Any() == true)
                                {
                                    foreach (RGReportRowViewModel rgR in rgReportViewModel.Changed)
                                    {
                                        if (rgReportRows.Where(r => r.ID == rgR.ID).FirstOrDefault() != null)
                                        {
                                            rgReportRows.Remove(rgReportRows.Where(r => r.ID == rgR.ID).FirstOrDefault());
                                            rgReportRows.Add(rgR);                                            
                                        }
                                    }
                                }
                            }

                            List<RGStatusViewModel> rgStatuses = GetAllRGStatuses();

                            if (rgReportRows.Any(p => p.RemarkText.Trim() == String.Empty))
                            {
                                saveMessage = "Save Incomplete Report. Fetching this RT No will fetch Same Report again";
                            }
                            //for the first report, deleted rows do not affect status of the casting but for later reports if even a single row
                            // is deleted, then the report can never be the final report (hence the casting will remain in pending state)
                            else if (rgReportRows.Any(p => p.RemarkText.ToUpper() != "ACCEPTABLE") ||
                                     ((!rgReportViewModel.First) && isRowDeleted))
                            {
                                saveMessage = "Mark Casting as Pending. At least one report is needed after this for this RT No";
                                rgReportViewModel.StatusID = rgStatuses.FirstOrDefault(p => p.Status == "CASTING UNDER REPAIR").ID;
                            }
                            else
                            {
                                saveMessage = "Mark Casting as complete. This will be Last Report for this RT No.";
                                rgReportViewModel.StatusID = rgStatuses.FirstOrDefault(p => p.Status == "COMPLETE").ID;
                            }

                            rgReportViewModel.Viewing = (rgReportRows.Any(p => p.FilmCount > 1)) ? "Single And Double" : "Single";
                        }
                        catch (Exception ex)
                        {
                            _logger.Error("EnterRadiographyReport->ValidateBeforeUpdatingTheReport-> Exception : " + Logging.GetFullException(ex));
                            return Json(new { isSuccess = false, rgReportViewModel = rgReportViewModel, message = EnterRadiographyReport.ErrorWhileValidatingBeforeSave });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Error("EnterRadiographyReport->ValidateBeforeUpdatingTheReport-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, rgReportViewModel = rgReportViewModel, message = EnterRadiographyReport.ErrorWhileValidatingBeforeSave });
            }

            return Json(new { isSuccess = true, rgReportViewModel = rgReportViewModel, saveMessage = saveMessage, message = EnterRadiographyReport.ValidationBeforeSaveCompleted });
        }

        /// <summary>
        /// Get all the Report statuses
        /// </summary>
        /// <returns></returns>
        public List<RGStatusViewModel> GetAllRGStatuses()
        {
            List<RGStatusViewModel> rgStatuses = new List<RGStatusViewModel>();
            string weburl = url + "RGReport/GetAllRGStatuses";
            try
            {
                HttpResponseMessage responseMessage = client.GetAsync(weburl).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    rgStatuses = JsonConvert.DeserializeObject<List<RGStatusViewModel>>(responseData);
                }
                else
                {
                    _logger.Error("EnterRadiographyReport->GetAllRGStatuses-> Exception : " + responseMessage.ReasonPhrase);
                }
            }
            catch (Exception ex)
            {
                _logger.Error("EnterRadiographyReport->GetAllRGStatuses-> Exception : " + Logging.GetFullException(ex));
            }

            return rgStatuses;
        }

        public JsonResult UpdatedReportStatus([FromBody] RGReportViewModel rgReportViewModel)
        {
            try
            {
                rgReportViewModel = UpdatedStatus(rgReportViewModel);
            }
            catch (Exception ex)
            {
                _logger.Error("EnterRadiographyReportController->UpdatedReportStatus-> Exception : " + Logging.GetFullException(ex));
            }

            return Json(new { isSuccess = true, rgReportViewModel = rgReportViewModel, message = EnterRadiographyReport.SourceOnEnergyUpdatedSuccessfully });
        }

        public JsonResult ReportTemplatesList()
        {
            List<string> reportTemplates = new List<string>();
            string absolutepath = Path.Combine(_hostEnvironment.ContentRootPath, "ReportTemplates");
            if (!Directory.Exists(absolutepath))
            {
                Directory.CreateDirectory(absolutepath);
            }

            if (Directory.Exists(absolutepath))
            {
                DirectoryInfo di = new DirectoryInfo(absolutepath);
                reportTemplates = di.GetFiles()
                    .Where(p => !(p.Name.ToLower().Contains("address") || p.Name.ToLower().Contains("change")))
                    .Select(p => p.Name).ToList();
            }

            return Json(new { isSuccess = true, reportTemplates = reportTemplates, message = "Report templates loaded successfully!" });
        }

        public JsonResult AddressStickerTemplatesList()
        {
            List<string> addressStickerTemplates = new List<string>();
            string absolutepath = Path.Combine(_hostEnvironment.ContentRootPath, "ReportTemplates");
            if (!Directory.Exists(absolutepath))
            {
                Directory.CreateDirectory(absolutepath);
            }

            if (Directory.Exists(absolutepath))
            {
                DirectoryInfo di = new DirectoryInfo(absolutepath);
                addressStickerTemplates = di.GetFiles().Where(p => p.Name.ToLower().Contains("address"))
                .Select(p => p.Name)
                .ToList();
            }

            return Json(new { isSuccess = true, addressStickerTemplates = addressStickerTemplates, message = "Address sticker templates loaded successfully!" });
        }
    }
}
