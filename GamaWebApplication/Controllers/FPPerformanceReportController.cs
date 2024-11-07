using Gama_Model.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Dynamic;
using Microsoft.Extensions.Configuration;
using Gama_Utilities.Utility;
using Gama_Utilities.Resources;
using GamaWebApplication.Helpers;
using GamaWebApplication.Filters;

namespace GamaWebApplication.Controllers
{
    [SessionTimeout]
    public class FPPerformanceReportController : Controller
    {
        HttpClient client;
        string url = string.Empty;
        private readonly IConfiguration config;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(FPPerformanceReportController));

        public FPPerformanceReportController(IConfiguration configuration)
        {
            config = configuration;
            url = config.GetSection("WebAPIUrl").Value;

            client = new HttpClient();
            client.BaseAddress = new Uri(url);
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        public Dictionary<string, string> RemarksColorCodeDic = new Dictionary<string, string>()
            {
                {"REPAIR", "^"},
                {"RETAKE", "^^"},
                {"RESHOOT", "^^^"}
            };
        public JsonResult GetFixedPatternPerformanceReport(string fpNo, bool like)
        {
            List<FixedPatternPerformanceRowViewModel> fixedPatternPerformanceRows = new List<FixedPatternPerformanceRowViewModel>();
            List<GridColumn> gridHeaderColumns = new List<GridColumn>();

            var dynamicFPPerformances = new List<dynamic>();
            UserViewModel userViewModel = Utilities.GetUserDetailsFromUserClaims(HttpContext);
            string weburl = url + string.Format("FPPerformanceReport/GetFixedPatternPerformanceReport?fpNo={0}&like={1}&userId={2}", fpNo, like, userViewModel.UserId);
            try
            {
                HttpResponseMessage responseMessage = client.GetAsync(weburl).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    fixedPatternPerformanceRows = JsonConvert.DeserializeObject<List<FixedPatternPerformanceRowViewModel>>(responseData);

                    if (fixedPatternPerformanceRows.Count > 0)
                    {
                        #region Grid Columns
                        GridColumn grdFpNo = new GridColumn { field = "FPNo", headerText = "FP No", width = "100" };
                        GridColumn grdRTNo = new GridColumn { field = "RTNo", headerText = "RT No", width = "100" };
                        GridColumn grdReportNo = new GridColumn { field = "ReportNo", headerText = "Report No", width = "100" };
                        GridColumn grdCoverage = new GridColumn { field = "Coverage", headerText = "Coverage", width = "100" };
                        GridColumn grdHeatNo = new GridColumn { field = "HeatNo", headerText = "Heat No", width = "100" };
                        GridColumn grdDate = new GridColumn { field = "Date", headerText = "Date", width = "120" };
                        gridHeaderColumns.Add(grdFpNo);
                        gridHeaderColumns.Add(grdRTNo);
                        gridHeaderColumns.Add(grdReportNo);
                        gridHeaderColumns.Add(grdCoverage);
                        gridHeaderColumns.Add(grdHeatNo);
                        gridHeaderColumns.Add(grdDate);
                        #endregion

                        string prevRTNo = "";

                        //get the columns in order first
                        string prevLocn = "";
                        foreach (var locseg in fixedPatternPerformanceRows
                                                .SelectMany(p => p.Locations)
                                                .SelectMany(l => l.Segments.Select(s => new Tuple<string, string>(l.Location, s.Segment)))
                                                .Distinct()
                                                .OrderBy(q => q.Item1).ThenBy(q => q.Item2))
                        {
                            string header = !string.IsNullOrEmpty(locseg.Item1) ? String.Concat(locseg.Item1, "-", locseg.Item2) : locseg.Item2;
                            string colname = "col" + header.Replace("-", "");
                            if (gridHeaderColumns.FirstOrDefault(p => p.field == header) == null)
                            {
                                GridColumn grdDynamicColumn = new GridColumn { field = colname, headerText = header, width = "80" };
                                gridHeaderColumns.Add(grdDynamicColumn);
                                prevLocn = locseg.Item1;
                            }
                        }

                        foreach (var rt in fixedPatternPerformanceRows)
                        {
                            dynamic expando = new ExpandoObject();
                            var dynamicDict = expando as IDictionary<string, object>;

                            dynamicDict.Add("FPNo", rt.FPNo);
                            dynamicDict.Add("RTNo", prevRTNo == rt.RTNo ? "" : rt.RTNo);
                            dynamicDict.Add("ReportNo", rt.ReportNo);
                            dynamicDict.Add("Coverage", rt.Coverage);
                            dynamicDict.Add("HeatNo", rt.HeatNo);
                            dynamicDict.Add("Date", rt.Date.ToString("dd/MM/yyyy"));
                            prevRTNo = rt.RTNo;

                            prevLocn = "";
                            foreach (var loc in rt.Locations)
                            {
                                foreach (var seg in loc.Segments)
                                {
                                    string header = String.Concat(loc.Location, "-", seg.Segment);
                                    string colname = "col" + header.Replace("-", "");
                                    //no need to show NSD - not any more
                                    dynamicDict.Add("col" + header.Replace("-", ""), seg.Observations.ToUpper());
                                    string colourCode;
                                    colourCode = RemarksColorCodeDic.ContainsKey(seg.RemarkText)
                                                     ? RemarksColorCodeDic[seg.RemarkText]
                                                     : string.Empty;
                                }
                            }

                            dynamicFPPerformances.Add(dynamicDict);
                        }
                    }
                }
                else
                {
                    _logger.Error("FPPerformanceReportController->GetFixedPatternPerformanceReport-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = FixedPatternPerformance.FPPerformanceReportLoadedSuccessfully });
                }
            }
            catch (System.Net.Sockets.SocketException ex)
            {
                _logger.Error("FPPerformanceReportController->GetFixedPatternPerformanceReport-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = FixedPatternPerformance.ErrorWhileLoadingFPPerformanceReport });
            }

            return Json(new { isSuccess = true, fixedPatternPerformanceRows = dynamicFPPerformances, gridHeaderColumns = gridHeaderColumns, message = FixedPatternPerformance.FPPerformanceReportLoadedSuccessfully });
        }

        public JsonResult GetFixedPatternPerformanceReportOld(string fpNo, bool like)
        {
            List<FixedPatternPerformanceRowViewModel> fixedPatternPerformanceRows = new List<FixedPatternPerformanceRowViewModel>();
            List<GridColumn> gridHeaderColumns = new List<GridColumn>();

            DataSet ds = new DataSet("ReportDataSet");
            var dynamicFPPerformances = new List<dynamic>();
            string weburl = url + string.Format("FPPerformanceReport/GetFixedPatternPerformanceReport?fpNo={0}&like={1}", fpNo, like);
            try
            {
                HttpResponseMessage responseMessage = client.GetAsync(weburl).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    fixedPatternPerformanceRows = JsonConvert.DeserializeObject<List<FixedPatternPerformanceRowViewModel>>(responseData);

                    DataTable reportTable = new DataTable("Report");

                    var cols = reportTable.Columns;
                    var rows = reportTable.Rows;

                    var segmentRow = reportTable.NewRow();
                    rows.Add(segmentRow);

                    AddTextColumn(reportTable, "FPNo", "FP No");
                    AddTextColumn(reportTable, "RTNo", "RT No");
                    AddTextColumn(reportTable, "ReportNo", "Report No");
                    AddTextColumn(reportTable, "Coverage", "Coverage");
                    AddTextColumn(reportTable, "HeatNo", "Heat No");
                    AddTextColumn(reportTable, "Date", "Date");

                    #region Grid Columns
                    GridColumn grdFpNo = new GridColumn { field = "FPNo", headerText = "FP No", width = "100" };
                    GridColumn grdRTNo = new GridColumn { field = "RTNo", headerText = "RT No", width = "100" };
                    GridColumn grdReportNo = new GridColumn { field = "ReportNo", headerText = "Report No", width = "100" };
                    GridColumn grdCoverage = new GridColumn { field = "Coverage", headerText = "Coverage", width = "100" };
                    GridColumn grdHeatNo = new GridColumn { field = "HeatNo", headerText = "Heat No", width = "100" };
                    GridColumn grdDate = new GridColumn { field = "Date", headerText = "Date", width = "100" };
                    gridHeaderColumns.Add(grdFpNo);
                    gridHeaderColumns.Add(grdRTNo);
                    gridHeaderColumns.Add(grdReportNo);
                    gridHeaderColumns.Add(grdCoverage);
                    gridHeaderColumns.Add(grdHeatNo);
                    gridHeaderColumns.Add(grdDate);
                    #endregion

                    segmentRow["FPNo"] = "FPNo";
                    segmentRow["ReportNo"] = "ReportNo";
                    segmentRow["RTNo"] = "RTNo";
                    segmentRow["HeatNo"] = "HeatNo";
                    segmentRow["Coverage"] = "Coverage";
                    segmentRow["Date"] = "Date";

                    string prevRTNo = "";

                    //get the columns in order first
                    string prevLocn = "";
                    foreach (var locseg in fixedPatternPerformanceRows
                                            .SelectMany(p => p.Locations)
                                            .SelectMany(l => l.Segments.Select(s => new Tuple<string, string>(l.Location, s.Segment)))
                                            .Distinct()
                                            .OrderBy(q => q.Item1).ThenBy(q => q.Item2))
                    {
                        string header = String.Concat(locseg.Item1, "-", locseg.Item2);
                        string colname = "col" + header.Replace("-", "");
                        if (cols.Cast<DataColumn>().FirstOrDefault(p => p.Caption == header) == null)
                        {
                            AddTextColumn(reportTable, colname, header);
                            GridColumn grdDynamicColumn = new GridColumn { field = colname, headerText = header, width = "100" };
                            gridHeaderColumns.Add(grdDynamicColumn);

                            prevLocn = locseg.Item1;
                            segmentRow[colname] = locseg.Item2;
                        }
                    }

                    foreach (var rt in fixedPatternPerformanceRows)
                    {
                        var row = reportTable.NewRow();
                        var rowWithColor = reportTable.NewRow();

                        row["FPNo"] = rowWithColor["FPNo"] = rt.FPNo; //txtFPNo.Text; //won't change throughout the report
                        row["RTNo"] = rowWithColor["RTNo"] = prevRTNo == rt.RTNo ? "" : rt.RTNo; //prevent same RT No from repeating
                        row["ReportNo"] = rowWithColor["ReportNo"] = rt.ReportNo;
                        row["Coverage"] = rowWithColor["Coverage"] = rt.Coverage;
                        row["HeatNo"] = rowWithColor["HeatNo"] = rt.HeatNo;
                        prevRTNo = rt.RTNo;
                        row["Date"] = rowWithColor["Date"] = rt.Date.ToString("dd/MM/yyyy");

                        dynamic expando = new ExpandoObject();
                        var dynamicDict = expando as IDictionary<string, object>;

                        dynamicDict.Add("FPNo", rt.FPNo);
                        dynamicDict.Add("RTNo", prevRTNo == rt.RTNo ? "" : rt.RTNo);
                        dynamicDict.Add("ReportNo", rt.ReportNo);
                        dynamicDict.Add("Coverage", rt.Coverage);
                        dynamicDict.Add("HeatNo", rt.HeatNo);
                        dynamicDict.Add("Date", rt.Date.ToString("dd/MM/yyyy"));

                        prevLocn = "";
                        foreach (var loc in rt.Locations)
                        {
                            foreach (var seg in loc.Segments)
                            {
                                string header = String.Concat(loc.Location, "-", seg.Segment);
                                string colname = "col" + header.Replace("-", "");
                                //no need to show NSD - not any more
                                row[colname] = seg.Observations.ToUpper();
                                dynamicDict.Add("col" + header.Replace("-", ""), seg.Observations.ToUpper());
                                string colourCode;
                                colourCode = RemarksColorCodeDic.ContainsKey(seg.RemarkText)
                                                 ? RemarksColorCodeDic[seg.RemarkText]
                                                 : string.Empty;
                                rowWithColor[colname] = seg.Observations.ToUpper() + colourCode;
                            }
                        }
                        rows.Add(row);

                        dynamicFPPerformances.Add(dynamicDict);
                    }

                    ds.Tables.Add(reportTable);
                }
            }
            catch (System.Net.Sockets.SocketException ex)
            {
                throw;
            }
            return Json(new { isSuccess = true, fixedPatternPerformanceRows = dynamicFPPerformances, gridHeaderColumns = gridHeaderColumns, message = "" });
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
