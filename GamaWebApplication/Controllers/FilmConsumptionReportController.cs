using Gama_Model.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using GamaWebApplication.Helpers;
using Microsoft.Extensions.Configuration;
using Gama_Utilities.Utility;
using Gama_Utilities.Resources;
using GamaWebApplication.Filters;

namespace GamaWebApplication.Controllers
{
    [SessionTimeout]
    public class FilmConsumptionReportController : Controller
    {
        HttpClient client;
        string url = string.Empty;
        private readonly IConfiguration config;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(FilmConsumptionReportController));

        public FilmConsumptionReportController(IConfiguration configuration)
        {
            config = configuration;
            url = config.GetSection("WebAPIUrl").Value;

            client = new HttpClient();
            client.BaseAddress = new Uri(url);
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        string[] rowTypes = new string[] { "ACCEPTABLE", "REPAIR", "RESHOOT", "RETAKE", "CHECKSHOT" };

        public IActionResult Index()
        {
            return View();
        }

        public JsonResult GetFilmConsumptionReport(int foundryId, DateTime fromDate, DateTime toDate)
        {
            List<FilmConsumptionReportRowViewModel> filmConsumptionReportRows = new List<FilmConsumptionReportRowViewModel>();
            List<GridColumn> gridHeaderColumns = new List<GridColumn>();
            List<GridColumn> gridSubHeaderColumns = new List<GridColumn>();

            var dynamicFilmConsumptionReports = new List<dynamic>();

            string weburl = url + string.Format("FilmConsumptionReport/GetFilmConsumptionReport?foundryId={0}&fromDate={1}&toDate={2}", foundryId,
                fromDate.ToString("yyyy/MM/dd"), toDate.ToString("yyyy/MM/dd"));
            try
            {
                HttpResponseMessage responseMessage = client.GetAsync(weburl).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    filmConsumptionReportRows = JsonConvert.DeserializeObject<List<FilmConsumptionReportRowViewModel>>(responseData);

                    if (filmConsumptionReportRows.Count > 0)
                    {

                        #region Grid Header Columns
                        GridColumn grdReportNo = new GridColumn { field = "ReportNo", headerText = "Report No", width = "120" };
                        GridColumn grdReportDate = new GridColumn { field = "ReportDate", headerText = "Report Date", width = "120" };
                        GridColumn grdFPNo = new GridColumn { field = "FPNo", headerText = "FP No", width = "100" };
                        GridColumn grdRTNo = new GridColumn { field = "RTNo", headerText = "RT No", width = "100" };
                        GridColumn grdReportTypeAndNo = new GridColumn { field = "ReportTypeAndNo", headerText = "Remarks", width = "100" };

                        gridHeaderColumns.Add(grdReportNo);
                        gridHeaderColumns.Add(grdReportDate);
                        gridHeaderColumns.Add(grdFPNo);
                        gridHeaderColumns.Add(grdRTNo);
                        gridHeaderColumns.Add(grdReportTypeAndNo);
                        #endregion

                        #region # Header and Sub header rows
                        dynamic expando = new ExpandoObject();
                        var dynamicDictHeaderRow = expando as IDictionary<string, object>;
                        dynamicDictHeaderRow.Add("ReportNo", "Report No");//set prevReportNo for next time
                        dynamicDictHeaderRow.Add("ReportDate", "Report Date");
                        dynamicDictHeaderRow.Add("FPNo", "FP No");
                        dynamicDictHeaderRow.Add("RTNo", "RT No");
                        dynamicDictHeaderRow.Add("ReportTypeAndNo", "Remarks");

                        expando = new ExpandoObject();
                        var dynamicDictSubHeaderRow = expando as IDictionary<string, object>;
                        dynamicDictSubHeaderRow.Add("ReportNo", "");//set prevReportNo for next time
                        dynamicDictSubHeaderRow.Add("ReportDate", "");
                        dynamicDictSubHeaderRow.Add("FPNo", "");
                        dynamicDictSubHeaderRow.Add("RTNo", "");
                        dynamicDictSubHeaderRow.Add("ReportTypeAndNo", "");
                        #endregion

                        #region # Get all energies
                        List<EnergyViewModel> allEnergies = new List<EnergyViewModel>();
                        string weburlEnergies = url + "Energy/GetAllEnergies";
                        try
                        {
                            HttpResponseMessage responseMessageEnegries = client.GetAsync(weburlEnergies).Result;
                            if (responseMessage.IsSuccessStatusCode)
                            {
                                var responseEnergyData = responseMessageEnegries.Content.ReadAsStringAsync().Result;
                                allEnergies = JsonConvert.DeserializeObject<List<EnergyViewModel>>(responseEnergyData);
                            }
                        }
                        catch (System.Net.Sockets.SocketException ex)
                        {
                            throw;
                        }
                        #endregion

                        //filmsize columns
                        foreach (var row in allEnergies)
                        {
                            int acceptableCount = 1;
                            foreach (var type in rowTypes)
                            {
                                if (type == "RETAKE")
                                {
                                    var colNameSingle = String.Format("{0}{1}{2}", row.Name, type, "SINGLE");
                                    GridColumn grdDynamicSingleColumn = new GridColumn { field = colNameSingle, headerText = " ", width = "75" };
                                    gridHeaderColumns.Add(grdDynamicSingleColumn);
                                    dynamicDictSubHeaderRow.Add(colNameSingle, "RTF");

                                    var colNameAdditional = String.Format("{0}{1}{2}", row.Name, type, "ADDITIONAL");
                                    GridColumn grdDynamicAdditionalColumn = new GridColumn { field = colNameAdditional, headerText = " ", width = "75" };
                                    gridHeaderColumns.Add(grdDynamicAdditionalColumn);
                                    dynamicDictSubHeaderRow.Add(colNameAdditional, "RTA");
                                }
                                else
                                {
                                    var colName = String.Format("{0}{1}", row.Name, type);
                                    GridColumn grdDynamicSingleColumn = new GridColumn { field = colName, headerText = type == "ACCEPTABLE" ? row.Name : " ", width = "85" };
                                    gridHeaderColumns.Add(grdDynamicSingleColumn);
                                    dynamicDictHeaderRow.Add(colName, type == "ACCEPTABLE" ? row.Name : " ");
                                    dynamicDictSubHeaderRow.Add(colName, type == "ACCEPTABLE" ? "T" : type == "REPAIR" ? "RP" : type == "CHECKSHOT" ? "CS" : "RS");
                                }

                                if (acceptableCount == 1)
                                {
                                    var colNameSingle = String.Format("{0}{1}{2}", row.Name, type, "SINGLE");
                                    GridColumn grdDynamicSingleColumn = new GridColumn { field = colNameSingle, headerText = "Single", width = "95" };
                                    gridHeaderColumns.Add(grdDynamicSingleColumn);
                                    dynamicDictHeaderRow.Add(colNameSingle, "Single");
                                    dynamicDictSubHeaderRow.Add(colNameSingle, "Film");

                                    var colNameAdditional = String.Format("{0}{1}{2}", row.Name, type, "ADDITIONAL");
                                    GridColumn grdDynamicAdditionalColumn = new GridColumn { field = colNameAdditional, headerText = "Additional", width = "120" };
                                    gridHeaderColumns.Add(grdDynamicAdditionalColumn);
                                    dynamicDictHeaderRow.Add(colNameAdditional, "Additional");
                                    dynamicDictSubHeaderRow.Add(colNameAdditional, "Film");
                                }
                                acceptableCount++;
                            }
                        }

                        //dynamicFilmConsumptionReports.Add(dynamicDictHeaderRow);
                        dynamicFilmConsumptionReports.Add(dynamicDictSubHeaderRow);

                        string prevReportNo = "";

                        expando = new ExpandoObject();
                        var dynamicDictRow = expando as IDictionary<string, object>;
                        dynamicDictRow = null;

                        float totalArea = 0, totalAreaAdditionalFilm = 0, totalAreaSignleFilm = 0, totalRTAreaAdditionalFilm = 0, totalRTAreaSingleFilm = 0;
                        string prevEnergy = String.Empty;

                        //the loop pivots the data wrt to energy and row types
                        foreach (var r in filmConsumptionReportRows.OrderBy(f=>f.ReportNo))
                        {
                            if (r.ReportNo != prevReportNo)
                            {
                                if (dynamicDictRow != null)
                                {
                                    if (!dynamicDictRow.ContainsKey(prevEnergy + "ACCEPTABLE"))
                                        dynamicDictRow.Add(prevEnergy + "ACCEPTABLE", totalArea);
                                    else
                                        dynamicDictRow[prevEnergy + "ACCEPTABLE"] = totalArea;

                                    if (!dynamicDictRow.ContainsKey(prevEnergy + "ACCEPTABLEADDITIONAL"))
                                        dynamicDictRow.Add(prevEnergy + "ACCEPTABLEADDITIONAL", totalAreaAdditionalFilm);
                                    else
                                        dynamicDictRow[prevEnergy + "ACCEPTABLEADDITIONAL"] = totalAreaAdditionalFilm;

                                    if (!dynamicDictRow.ContainsKey(prevEnergy + "ACCEPTABLESINGLE"))
                                        dynamicDictRow.Add(prevEnergy + "ACCEPTABLESINGLE", totalAreaSignleFilm);
                                    else
                                        dynamicDictRow[prevEnergy + "ACCEPTABLESINGLE"] = totalAreaSignleFilm;

                                    if (!dynamicDictRow.ContainsKey(prevEnergy + "RTADDITIONAL"))
                                        dynamicDictRow.Add(prevEnergy + "RTADDITIONAL", totalRTAreaAdditionalFilm);
                                    else
                                        dynamicDictRow[prevEnergy + "RTADDITIONAL"] = totalRTAreaAdditionalFilm;

                                    if (!dynamicDictRow.ContainsKey(prevEnergy + "RTSINGLE"))
                                        dynamicDictRow.Add(prevEnergy + "RTSINGLE", totalRTAreaSingleFilm);
                                    else
                                        dynamicDictRow[prevEnergy + "RTSINGLE"] = totalRTAreaSingleFilm;

                                    totalArea = 0;
                                    totalAreaAdditionalFilm = 0;
                                    totalAreaSignleFilm = 0;
                                    totalRTAreaAdditionalFilm = 0;
                                    totalRTAreaSingleFilm = 0;

                                    dynamicFilmConsumptionReports.Add(dynamicDictRow);
                                }

                                expando = new ExpandoObject();
                                dynamicDictRow = expando as IDictionary<string, object>;
                                dynamicDictRow.Add("ReportNo", prevReportNo = r.ReportNo);
                                dynamicDictRow.Add("ReportDate", r.Date);
                                dynamicDictRow.Add("FPNo", r.FPNo);
                                dynamicDictRow.Add("RTNo", r.RTNo);
                                dynamicDictRow.Add("ReportTypeAndNo", r.ReportTypeAndNo);
                            }

                            if (r.Energy != prevEnergy)
                            {
                                if (!dynamicDictRow.ContainsKey(prevEnergy + "ACCEPTABLE"))
                                    dynamicDictRow.Add(prevEnergy + "ACCEPTABLE", totalArea);
                                else
                                    dynamicDictRow[prevEnergy + "ACCEPTABLE"] = totalArea;

                                if (!dynamicDictRow.ContainsKey(prevEnergy + "ACCEPTABLEADDITIONAL"))
                                    dynamicDictRow.Add(prevEnergy + "ACCEPTABLEADDITIONAL", totalAreaAdditionalFilm);
                                else
                                    dynamicDictRow[prevEnergy + "ACCEPTABLEADDITIONAL"] = totalAreaAdditionalFilm;

                                if (!dynamicDictRow.ContainsKey(prevEnergy + "ACCEPTABLESINGLE"))
                                    dynamicDictRow.Add(prevEnergy + "ACCEPTABLESINGLE", totalAreaSignleFilm);
                                else
                                    dynamicDictRow[prevEnergy + "ACCEPTABLESINGLE"] = totalAreaSignleFilm;

                                if (!dynamicDictRow.ContainsKey(prevEnergy + "RTADDITIONAL"))
                                    dynamicDictRow.Add(prevEnergy + "RTADDITIONAL", totalRTAreaAdditionalFilm);
                                else
                                    dynamicDictRow[prevEnergy + "RTADDITIONAL"] = totalRTAreaAdditionalFilm;

                                if (!dynamicDictRow.ContainsKey(prevEnergy + "RTSINGLE"))
                                    dynamicDictRow.Add(prevEnergy + "RTSINGLE", totalRTAreaSingleFilm);
                                else
                                    dynamicDictRow[prevEnergy + "RTSINGLE"] = totalRTAreaSingleFilm;

                                totalArea = 0;
                                totalAreaAdditionalFilm = 0;
                                totalAreaSignleFilm = 0;
                                totalRTAreaAdditionalFilm = 0;
                                totalRTAreaSingleFilm = 0;
                            }

                            if (!dynamicDictRow.ContainsKey(r.Energy + r.RowType))
                                dynamicDictRow.Add(r.Energy + r.RowType, r.Area);
                            else
                                dynamicDictRow[r.Energy + r.RowType] = r.Area;

                            if (!dynamicDictRow.ContainsKey(r.Energy + r.RowType + "ADDITIONAL"))
                                dynamicDictRow.Add(r.Energy + r.RowType + "ADDITIONAL", r.AreaAdditionalFilm);
                            else
                                dynamicDictRow[r.Energy + r.RowType + "ADDITIONAL"] = r.AreaAdditionalFilm;

                            if (!dynamicDictRow.ContainsKey(r.Energy + r.RowType + "SINGLE"))
                                dynamicDictRow.Add(r.Energy + r.RowType + "SINGLE", r.AreaSingleFilm);
                            else
                                dynamicDictRow[r.Energy + r.RowType + "SINGLE"] = r.AreaSingleFilm;

                            totalArea += r.Area;
                            totalAreaAdditionalFilm += r.AreaAdditionalFilm;
                            totalAreaSignleFilm += r.AreaSingleFilm;

                            prevEnergy = r.Energy;
                        }

                        //last report row
                        if (dynamicDictRow != null) //rows.Add(dataRow);
                        {
                            if (!dynamicDictRow.ContainsKey(prevEnergy + "ACCEPTABLE"))
                                dynamicDictRow.Add(prevEnergy + "ACCEPTABLE", totalArea);
                            else
                                dynamicDictRow[prevEnergy + "ACCEPTABLE"] = totalArea;

                            if (!dynamicDictRow.ContainsKey(prevEnergy + "ACCEPTABLEADDITIONAL"))
                                dynamicDictRow.Add(prevEnergy + "ACCEPTABLEADDITIONAL", totalAreaAdditionalFilm);
                            else
                                dynamicDictRow[prevEnergy + "ACCEPTABLEADDITIONAL"] = totalAreaAdditionalFilm;

                            if (!dynamicDictRow.ContainsKey(prevEnergy + "ACCEPTABLESINGLE"))
                                dynamicDictRow.Add(prevEnergy + "ACCEPTABLESINGLE", totalAreaSignleFilm);
                            else
                                dynamicDictRow[prevEnergy + "ACCEPTABLESINGLE"] = totalAreaSignleFilm;

                            if (!dynamicDictRow.ContainsKey(prevEnergy + "RTADDITIONAL"))
                                dynamicDictRow.Add(prevEnergy + "RTADDITIONAL", totalRTAreaAdditionalFilm);
                            else
                                dynamicDictRow[prevEnergy + "RTADDITIONAL"] = totalRTAreaAdditionalFilm;

                            if (!dynamicDictRow.ContainsKey(prevEnergy + "RTSINGLE"))
                                dynamicDictRow.Add(prevEnergy + "RTSINGLE", totalRTAreaSingleFilm);
                            else
                                dynamicDictRow[prevEnergy + "RTSINGLE"] = totalRTAreaSingleFilm;

                            totalArea = 0;
                            totalAreaAdditionalFilm = 0;
                            totalAreaSignleFilm = 0;
                            totalRTAreaAdditionalFilm = 0;
                            totalRTAreaSingleFilm = 0;
                            dynamicFilmConsumptionReports.Add(dynamicDictRow);
                        }

                        expando = new ExpandoObject();
                        var dynamicDictTotalRow = expando as IDictionary<string, object>;

                        foreach (var row in allEnergies)
                        {
                            int acceptableCount = 1;
                            foreach (var type in rowTypes)
                            {
                                var colName = String.Format("{0}{1}", row.Name, type);

                                if (type == "RETAKE")
                                {
                                    var colNameSingle = String.Format("{0}{1}{2}", row.Name, type, "SINGLE");
                                    try
                                    {
                                        if (!dynamicDictTotalRow.ContainsKey(colNameSingle))
                                            dynamicDictTotalRow.Add(colNameSingle, Utilities.CalculateSum(dynamicFilmConsumptionReports, colNameSingle));
                                        else
                                            dynamicDictRow[colNameSingle] = Utilities.CalculateSum(dynamicFilmConsumptionReports, colNameSingle);
                                    }
                                    catch (Exception)
                                    {
                                        if (!dynamicDictTotalRow.ContainsKey(colNameSingle))
                                            dynamicDictTotalRow.Add(colNameSingle, 0);
                                    }

                                    var colNameAdditional = String.Format("{0}{1}{2}", row.Name, type, "ADDITIONAL");
                                    try
                                    {
                                        if (!dynamicDictTotalRow.ContainsKey(colNameAdditional))
                                            dynamicDictTotalRow.Add(colNameAdditional, Utilities.CalculateSum(dynamicFilmConsumptionReports, colNameAdditional));
                                        else
                                            dynamicDictRow[colNameAdditional] = Utilities.CalculateSum(dynamicFilmConsumptionReports, colNameAdditional);
                                    }
                                    catch (Exception)
                                    {
                                        if (!dynamicDictTotalRow.ContainsKey(colNameAdditional))
                                            dynamicDictTotalRow.Add(colNameAdditional, 0);
                                    }
                                }
                                else
                                {
                                    try
                                    {
                                        if (!dynamicDictTotalRow.ContainsKey(colName))
                                            dynamicDictTotalRow.Add(colName, Utilities.CalculateSum(dynamicFilmConsumptionReports, colName));
                                        else
                                            dynamicDictRow[colName] = Utilities.CalculateSum(dynamicFilmConsumptionReports, colName);
                                    }
                                    catch (Exception)
                                    {
                                        if (!dynamicDictTotalRow.ContainsKey(colName))
                                            dynamicDictTotalRow.Add(colName, 0);
                                    }
                                }

                                if (acceptableCount == 1)
                                {
                                    var colNameAdditional = String.Format("{0}{1}{2}", row.Name, type, "ADDITIONAL");
                                    try
                                    {
                                        if (!dynamicDictTotalRow.ContainsKey(colNameAdditional))
                                            dynamicDictTotalRow.Add(colNameAdditional, Utilities.CalculateSum(dynamicFilmConsumptionReports, colNameAdditional));
                                        else
                                            dynamicDictRow[colNameAdditional] = Utilities.CalculateSum(dynamicFilmConsumptionReports, colNameAdditional);
                                    }
                                    catch (Exception)
                                    {
                                        if (!dynamicDictTotalRow.ContainsKey(colNameAdditional))
                                            dynamicDictTotalRow.Add(colNameAdditional, 0);
                                    }

                                    var colNameSingle = String.Format("{0}{1}{2}", row.Name, type, "SINGLE");
                                    try
                                    {
                                        if (!dynamicDictTotalRow.ContainsKey(colNameSingle))
                                            dynamicDictTotalRow.Add(colNameSingle, Utilities.CalculateSum(dynamicFilmConsumptionReports, colNameSingle));
                                        else
                                            dynamicDictRow[colNameSingle] = Utilities.CalculateSum(dynamicFilmConsumptionReports, colNameSingle);
                                    }
                                    catch (Exception)
                                    {
                                        if (!dynamicDictTotalRow.ContainsKey(colNameSingle))
                                            dynamicDictTotalRow.Add(colNameSingle, 0);
                                    }
                                }
                                acceptableCount++;
                            }
                        }

                        dynamicFilmConsumptionReports.Add(dynamicDictTotalRow);
                    }
                }
                else
                {
                    _logger.Error("FilmConsumptionReportController->GetFilmConsumptionReport-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = FilmConsumptionReport.ErrorWhileLoadingFilmConsumptionReport });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("FilmConsumptionReportController->GetFilmConsumptionReport-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = FilmConsumptionReport.ErrorWhileLoadingFilmConsumptionReport });
            }

            return Json(new { isSuccess = true, filmConsumptionReportRows = dynamicFilmConsumptionReports, gridHeaderColumns = gridHeaderColumns, message = FilmConsumptionReport.FilmConsumptionReportLoadedSuccessfully });
        }
    }
}
