using Gama_Model.ViewModel;
using Gama_Utilities.Resources;
using Gama_Utilities.Utility;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using GamaWebApplication.Filters;

namespace GamaWebApplication.Controllers
{
    [SessionTimeout]
    public class ShiftWisePerformanceController : Controller
    {
        HttpClient client;
        string url = string.Empty;
        private readonly IConfiguration config;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(ShiftWisePerformanceController));

        public ShiftWisePerformanceController(IConfiguration configuration)
        {
            config = configuration;
            url = config.GetSection("WebAPIUrl").Value;

            client = new HttpClient();
            client.BaseAddress = new Uri(url);
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        public JsonResult GetShiftWisePerformanceReport(DateTime fromDate, DateTime toDate, int technicianId = -1)
        {
            List<GridColumn> gridHeaderColumns = new List<GridColumn>();
            List<GridColumn> gridSubHeaderColumns = new List<GridColumn>();

            var dynamicShiftWisePerformanceRowRows = new List<dynamic>();

            List<ShiftWisePerformanceRowViewModel> shiftWisePerformanceRowRows = new List<ShiftWisePerformanceRowViewModel>();

            string weburl = url + string.Format("ShiftwisePerformanceReport/GetShiftWisePerformanceReport?fromDate={0}&toDate={1}&technicianId={2}",
                fromDate.ToString("yyyy/MM/dd"), toDate.ToString("yyyy/MM/dd"), technicianId);

            List<FilmSizeViewModel> allFilmSizes = new List<FilmSizeViewModel>();
            string weburlFilmSize = url + "FilmSize/GetAllFilmSizes";
            try
            {
                HttpResponseMessage responseMessage = client.GetAsync(weburlFilmSize).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    allFilmSizes = JsonConvert.DeserializeObject<List<FilmSizeViewModel>>(responseData);
                }
            }
            catch (System.Net.Sockets.SocketException ex)
            {
                throw;
            }

            DataSet ds = new DataSet("ReportDataSet");

            try
            {
                HttpResponseMessage responseMessage = client.GetAsync(weburl).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    shiftWisePerformanceRowRows = JsonConvert.DeserializeObject<List<ShiftWisePerformanceRowViewModel>>(responseData);

                    if (shiftWisePerformanceRowRows.Count > 0)
                    {

                        DataTable reportTable = new DataTable("Report");
                        var cols = reportTable.Columns;
                        var rows = reportTable.Rows;

                        DataRow headerRow = reportTable.NewRow();
                        rows.Add(headerRow);

                        DataRow subHeaderRow = reportTable.NewRow();
                        rows.Add(subHeaderRow);

                        #region Grid Columns
                        GridColumn grdTechnicians = new GridColumn { field = "Technicians", headerText = "Technicians", width = "100" };
                        GridColumn grdDate = new GridColumn { field = "Date", headerText = "Date", width = "100" };
                        GridColumn grdShift = new GridColumn { field = "Shift", headerText = "Shift", width = "100" };
                        gridHeaderColumns.Add(grdTechnicians);
                        gridHeaderColumns.Add(grdDate);
                        gridHeaderColumns.Add(grdShift);

                        gridSubHeaderColumns.Add(grdTechnicians);
                        gridSubHeaderColumns.Add(grdDate);
                        gridSubHeaderColumns.Add(grdShift);
                        #endregion

                        AddTextColumn(reportTable, "Technicians", "Technicians");
                        AddTextColumn(reportTable, "Date", "Date");
                        AddTextColumn(reportTable, "Shift", "Shift");

                        headerRow["Technicians"] = "Technicians";
                        headerRow["Date"] = "Date";
                        headerRow["Shift"] = "Shift";

                        subHeaderRow["Technicians"] = "";
                        subHeaderRow["Date"] = "";
                        subHeaderRow["Shift"] = "";

                        //filmsize columns
                        foreach (var row in allFilmSizes.OrderBy(p => p.Area))
                        {
                            var totalcol = "Film" + row.Name.Replace(".", "dot") + "Total";
                            var rtcol = "Film" + row.Name.Replace(".", "dot") + "RT";
                            AddTextColumn(reportTable, totalcol, totalcol);
                            AddTextColumn(reportTable, rtcol, rtcol);

                            #region Grid Columns
                            GridColumn grdDynamicColumn1 = new GridColumn { field = totalcol, headerText = totalcol, width = "100" };
                            gridHeaderColumns.Add(grdDynamicColumn1);
                            gridSubHeaderColumns.Add(grdDynamicColumn1);

                            GridColumn grdDynamicColumn2 = new GridColumn { field = rtcol, headerText = rtcol, width = "100" };
                            gridHeaderColumns.Add(grdDynamicColumn2);
                            gridSubHeaderColumns.Add(grdDynamicColumn2);
                            #endregion

                            headerRow[totalcol] = row.Name;
                            headerRow[rtcol] = "";
                            subHeaderRow[totalcol] = "Total";
                            subHeaderRow[rtcol] = "RT";
                        }

                        #region Grid Columns
                        GridColumn grdTotalFilms = new GridColumn { field = "TotalFilms", headerText = "Total Films Taken", width = "100" };
                        GridColumn grdTotalRetakes = new GridColumn { field = "TotalRetakes", headerText = "Total Retakes", width = "100" };
                        GridColumn grdRTPercent = new GridColumn { field = "RTPercent", headerText = "RT % by No", width = "100" };
                        GridColumn grdRTPercentByArea = new GridColumn { field = "RTPercentByArea", headerText = "RT % by Area", width = "100" };

                        gridHeaderColumns.Add(grdTotalFilms);
                        gridHeaderColumns.Add(grdTotalRetakes);
                        gridHeaderColumns.Add(grdRTPercent);
                        gridHeaderColumns.Add(grdRTPercentByArea);

                        gridSubHeaderColumns.Add(grdTotalFilms);
                        gridSubHeaderColumns.Add(grdTotalRetakes);
                        gridSubHeaderColumns.Add(grdRTPercent);
                        gridSubHeaderColumns.Add(grdRTPercentByArea);
                        #endregion

                        AddTextColumn(reportTable, "TotalFilms", "Total Films Taken");
                        AddTextColumn(reportTable, "TotalRetakes", "Total Retakes");
                        AddTextColumn(reportTable, "RTPercent", "RT % by No");
                        AddTextColumn(reportTable, "RTPercentByArea", "RT % by Area");

                        headerRow["TotalFilms"] = "Total Films Taken";
                        headerRow["TotalRetakes"] = "Total Retakes";
                        headerRow["RTPercent"] = "RT % by No";
                        headerRow["RTPercentByArea"] = "RT % by Area";

                        subHeaderRow["TotalFilms"] = "";
                        subHeaderRow["TotalRetakes"] = "";
                        subHeaderRow["RTPercent"] = "";
                        subHeaderRow["RTPercentByArea"] = "";

                        foreach (var r in shiftWisePerformanceRowRows)
                        {
                            DataRow row = reportTable.NewRow();
                            row["Technicians"] = r.Technicians;
                            row["Date"] = r.Date;
                            row["Shift"] = r.Shift;

                            dynamic expando = new ExpandoObject();
                            var dynamicDict = expando as IDictionary<string, object>;

                            dynamicDict.Add("Technicians", r.Technicians);
                            dynamicDict.Add("Date", r.Date);
                            dynamicDict.Add("Shift", r.Shift);


                            foreach (var energy in r.FilmAreaRows)
                            {
                                row["Film" + energy.FilmSize.Replace(".", "dot") + "Total"] = energy.Total;
                                row["Film" + energy.FilmSize.Replace(".", "dot") + "RT"] = energy.RT;

                                dynamicDict.Add("Film" + energy.FilmSize.Replace(".", "dot") + "Total", energy.Total);
                                dynamicDict.Add("Film" + energy.FilmSize.Replace(".", "dot") + "RT", energy.RT);
                            }

                            row["TotalFilms"] = r.TotalFilmsTaken;
                            row["TotalRetakes"] = r.TotalRetakes;
                            row["RTPercent"] = r.RTPercent.ToString("F2");
                            row["RTPercentByArea"] = r.RTPercentByArea.ToString("F2");

                            dynamicDict.Add("TotalFilms", r.TotalFilmsTaken);
                            dynamicDict.Add("TotalRetakes", r.TotalRetakes);
                            dynamicDict.Add("RTPercent", r.RTPercent.ToString("F2"));
                            dynamicDict.Add("RTPercentByArea", r.RTPercentByArea.ToString("F2"));

                            dynamicShiftWisePerformanceRowRows.Add(dynamicDict);

                            rows.Add(row);
                        }


                        ds.Tables.Add(reportTable);
                    }
                    else
                    {
                        _logger.Error("ShiftWisePerformanceController->GetShiftWisePerformanceReport-> Exception : " + responseMessage.ReasonPhrase);
                        return Json(new { isSuccess = false, message = ShiftWisePerformance.ErrorWhileLoadingShiftwisePerformanceReport });
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Error("ShiftWisePerformanceController->GetShiftWisePerformanceReport-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = ShiftWisePerformance.ErrorWhileLoadingShiftwisePerformanceReport });
            }

            return Json(new { isSuccess = true, shiftWisePerformanceRowRows = dynamicShiftWisePerformanceRowRows, gridHeaderColumns = gridHeaderColumns, gridSubHeaderColumns = gridSubHeaderColumns, message = ShiftWisePerformance.ShiftwisePerformanceReportLoadedSuccessfully });
        }

        private static void AddTextColumn(DataTable reportTable, String columnName, String caption)
        {
            DataColumn dc = new DataColumn(columnName);
            dc.Caption = caption;
            dc.ReadOnly = false;
            dc.DataType = typeof(String);
            reportTable.Columns.Add(dc);
        }
    }
}
