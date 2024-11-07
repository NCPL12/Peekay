using Gama_Model.ViewModel;
using GamaWebApplication.Helpers;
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
using Gama_Utilities.Resources;
using Gama_Utilities.Utility;
using GamaWebApplication.Filters;

namespace GamaWebApplication.Controllers
{
    [SessionTimeout]
    public class CastingHandledReportController : Controller
    {
        HttpClient client;
        string url = string.Empty;
        private readonly IConfiguration config;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(CastingHandledReportController));

        public CastingHandledReportController(IConfiguration configuration)
        {
            config = configuration;
            url = config.GetSection("WebAPIUrl").Value;

            client = new HttpClient();
            client.Timeout = TimeSpan.FromMinutes(10);
            client.BaseAddress = new Uri(url);
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));            
        }

        string[] rowTypes = new string[] { "ACCEPTABLE", "REPAIR", "RESHOOT", "RETAKE" };

        public IActionResult Index()
        {
            return View();
        }

        public JsonResult GetCastingHandledReport(int foundryId, DateTime fromDate, DateTime toDate)
        {
            List<FilmConsumptionReportRowViewModel> filmConsumptionReportRows = new List<FilmConsumptionReportRowViewModel>();
            List<GridColumn> gridHeaderColumns = new List<GridColumn>();

            var dynamicCastingHandledReports = new List<dynamic>();
            string weburl = url + string.Format("CastingHandledReport/GetCastingHandledReport?foundryId={0}&fromDate={1}&toDate={2}", foundryId,
                fromDate.ToString("yyyy/MM/dd"), toDate.ToString("yyyy/MM/dd"));
            try
            {
                _logger.Info("GetCastingHandledReport --> Query started : " + DateTime.Now.ToString("dd-MM-yyy HH:mm:ss"));
                HttpResponseMessage responseMessage = client.GetAsync(weburl).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    filmConsumptionReportRows = JsonConvert.DeserializeObject<List<FilmConsumptionReportRowViewModel>>(responseData);

                    _logger.Info("GetCastingHandledReport --> Query ended : " + DateTime.Now.ToString("dd-MM-yyy HH:mm:ss"));

                    if (filmConsumptionReportRows.Count > 0)
                    {

                        #region Grid Columns
                        GridColumn grdReportNo = new GridColumn { field = "ReportNo", headerText = "Report No", width = "150" };
                        GridColumn grdReportDate = new GridColumn { field = "ReportDate", headerText = "Report Date", width = "150" };
                        GridColumn grdDateOfTest = new GridColumn { field = "DateOfTest", headerText = "Date of Test", width = "150" };
                        GridColumn grdRTNo = new GridColumn { field = "RTNo", headerText = "RT No", width = "150" };

                        gridHeaderColumns.Add(grdReportNo);
                        gridHeaderColumns.Add(grdReportDate);
                        gridHeaderColumns.Add(grdDateOfTest);
                        gridHeaderColumns.Add(grdRTNo);
                        #endregion

                        #region # Sub header rows
                        dynamic expando = new ExpandoObject();
                        var dynamicDictSubHeaderRow = expando as IDictionary<string, object>;
                        dynamicDictSubHeaderRow.Add("ReportNo", "");//set prevReportNo for next time
                        dynamicDictSubHeaderRow.Add("ReportDate", "");
                        dynamicDictSubHeaderRow.Add("DateOfTest", "");
                        dynamicDictSubHeaderRow.Add("RTNo", "");
                        #endregion

                        int highestNoOfRepair = filmConsumptionReportRows.Select(p => p.ReshootNo).Max();

                        int rowIndexForFresh = 0;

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
                        catch (System.Net.Sockets.SocketException ex)
                        {
                            throw;
                        }
                        #endregion

                        foreach (var row in allEnergies)
                        {
                            var colName = "Fresh" + row.Name;
                            var colHeaderText = rowIndexForFresh == 0 ? "Fresh " : string.Empty;
                            GridColumn grdDynamicColumn = new GridColumn { field = colName, headerText = colHeaderText, width = "150" };
                            gridHeaderColumns.Add(grdDynamicColumn);
                            dynamicDictSubHeaderRow.Add(colName, row.Name);
                            rowIndexForFresh++;
                        }

                        //Repair columns
                        for (int i = 0; i < highestNoOfRepair; i++)
                        {
                            int rowIndex = 0;
                            foreach (var row in allEnergies)
                            {
                                var colName = "Repair" + (i + 1) + row.Name;
                                var colHeaderText = rowIndex == 0 ? "Repair " + (i + 1) : string.Empty;

                                GridColumn grdDynamicColumn = new GridColumn { field = colName, headerText = colHeaderText, width = "150" };
                                gridHeaderColumns.Add(grdDynamicColumn);
                                dynamicDictSubHeaderRow.Add(colName, row.Name);
                                rowIndex++;
                            }
                        }

                        //Reshoot columns
                        for (int i = 0; i < highestNoOfRepair; i++)
                        {
                            int rowIndex = 0;
                            foreach (var row in allEnergies)
                            {
                                var colName = "Reshoot" + (i + 1) + row.Name;
                                var colHeaderText = rowIndex == 0 ? "Reshoot " + (i + 1) : string.Empty;

                                GridColumn grdDynamicColumn = new GridColumn { field = colName, headerText = colHeaderText, width = "150" };
                                gridHeaderColumns.Add(grdDynamicColumn);
                                dynamicDictSubHeaderRow.Add(colName, row.Name);
                                rowIndex++;
                            }
                        }

                        //Retake columns
                        for (int i = 0; i < highestNoOfRepair; i++)
                        {
                            int rowIndex = 0;
                            foreach (var row in allEnergies)
                            {
                                var colName = "Retake" + (i + 1) + row.Name;
                                var colHeaderText = rowIndex == 0 ? "Retake " + (i + 1) : string.Empty;
                                GridColumn grdDynamicColumn = new GridColumn { field = colName, headerText = colHeaderText, width = "150" };
                                gridHeaderColumns.Add(grdDynamicColumn);
                                dynamicDictSubHeaderRow.Add(colName, row.Name);
                                rowIndex++;
                            }
                        }

                        //Retake columns
                        for (int i = 0; i < highestNoOfRepair; i++)
                        {
                            int rowIndex = 0;
                            foreach (var row in allEnergies)
                            {
                                var colName = "Checkshot" + (i + 1) + row.Name;
                                var colHeaderText = rowIndex == 0 ? "Checkshot " + (i + 1) : string.Empty;
                                GridColumn grdDynamicColumn = new GridColumn { field = colName, headerText = colHeaderText, width = "150" };
                                gridHeaderColumns.Add(grdDynamicColumn);
                                dynamicDictSubHeaderRow.Add(colName, row.Name);
                                rowIndex++;
                            }
                        }

                        dynamicCastingHandledReports.Add(dynamicDictSubHeaderRow);

                        int countForInnerLoop = 0;
                        int noOfInnerLoops = filmConsumptionReportRows.Where(p => p.ReshootNo != 0).Count();
                        List<RGReportViewModel> rgReportList = new List<RGReportViewModel>();

                        expando = new ExpandoObject();

                        foreach (var filmConsumptionReportRow in filmConsumptionReportRows)
                        {
                            if (filmConsumptionReportRow.ReshootNo == 0)
                            {
                            }
                            else
                            {
                                #region Get RG Reports
                                List<RGReportViewModel> rgReports = new List<RGReportViewModel>();
                                string weburlGetRGReportsOnRtNoAndReshootNoForReportQuery = url + string.Format("CastingHandledReport/GetRGReportsOnRtNoAndReshootNoForReport?rtNo={0}&reshootNo={1}", filmConsumptionReportRow.RTNo,
                                                            (filmConsumptionReportRow.ReshootNo - 1));
                                try
                                {
                                    HttpResponseMessage responseMessageGetRGReportsOnRtNoAndReshootNoForReportQuery = client.GetAsync(weburlGetRGReportsOnRtNoAndReshootNoForReportQuery).Result;
                                    if (responseMessage.IsSuccessStatusCode)
                                    {
                                        var responseGetRGReportsOnRtNoAndReshootNoForReportQuery = responseMessageGetRGReportsOnRtNoAndReshootNoForReportQuery.Content.ReadAsStringAsync().Result;
                                        rgReports = JsonConvert.DeserializeObject<List<RGReportViewModel>>(responseGetRGReportsOnRtNoAndReshootNoForReportQuery);
                                        rgReportList.AddRange(rgReports);
                                    }
                                }
                                catch (System.Net.Sockets.SocketException ex)
                                {
                                    throw;
                                }
                                #endregion

                                countForInnerLoop++;

                                if (noOfInnerLoops == countForInnerLoop)
                                {
                                    foreach (var filmConsumptionReportRowInner in filmConsumptionReportRows)
                                    {
                                        string prevReportNo = "";
                                        expando = new ExpandoObject();
                                        var dynamicDict = expando as IDictionary<string, object>;
                                        string prevEnergy = String.Empty;

                                        if (filmConsumptionReportRowInner.ReportNo != prevReportNo)
                                        {
                                            if (filmConsumptionReportRowInner.ReshootNo == 0)
                                            {
                                                dynamicDict.Add("ReportNo", prevReportNo = filmConsumptionReportRowInner.ReportNo);//set prevReportNo for next time
                                                dynamicDict.Add("ReportDate", filmConsumptionReportRowInner.Date);
                                                dynamicDict.Add("DateOfTest", filmConsumptionReportRowInner.DateOfTest);
                                                dynamicDict.Add("RTNo", filmConsumptionReportRowInner.RTNo);
                                                dynamicDict.Add("FreshCo 60", filmConsumptionReportRowInner.AreaInCo);
                                                dynamicDict.Add("FreshIr 192", filmConsumptionReportRowInner.AreaInIr);

                                                dynamicCastingHandledReports.Add(dynamicDict);
                                            }
                                            else
                                            {
                                                RGReportViewModel rgReport = rgReportList.Where(p => p.RTNo == filmConsumptionReportRowInner.RTNo &&
                                                        p.ReshootNo == (filmConsumptionReportRowInner.ReshootNo - 1)).FirstOrDefault();
                                                float repairAreaCo = 0;
                                                float reshootAreaCo = 0;
                                                float retakeAreaCo = 0;
                                                float checkshotAreaCo = 0;
                                                float repairAreaIr = 0;
                                                float reshootAreaIr = 0;
                                                float retakeAreaIr = 0;
                                                float checkshotAreaIr = 0;

                                                if (rgReport != null)
                                                {
                                                    foreach (RGReportRowViewModel reportRow in rgReport.RGReportRows)
                                                    {
                                                        if (reportRow.RemarkID == 1)
                                                        {
                                                            if (reportRow.EnergyID == 1)
                                                                repairAreaCo += reportRow.FilmSize.Area * reportRow.FilmCount;
                                                            else
                                                                repairAreaIr += reportRow.FilmSize.Area * reportRow.FilmCount;
                                                        }
                                                        else if (reportRow.RemarkID == 3)
                                                        {
                                                            if (reportRow.EnergyID == 1)
                                                                reshootAreaCo += reportRow.FilmSize.Area * reportRow.FilmCount;
                                                            else
                                                                reshootAreaIr += reportRow.FilmSize.Area * reportRow.FilmCount;
                                                        }
                                                        else if (reportRow.RemarkID == 4)
                                                        {
                                                            if (reportRow.EnergyID == 1)
                                                                retakeAreaCo += reportRow.FilmSize.Area * reportRow.FilmCount;
                                                            else
                                                                retakeAreaIr += reportRow.FilmSize.Area * reportRow.FilmCount;
                                                        }
                                                        else if (reportRow.RemarkID == 5)
                                                        {
                                                            if (reportRow.EnergyID == 1)
                                                                checkshotAreaCo += reportRow.FilmSize.Area * reportRow.FilmCount;
                                                            else
                                                                checkshotAreaIr += reportRow.FilmSize.Area * reportRow.FilmCount;
                                                        }
                                                    }
                                                }

                                                expando = new ExpandoObject();
                                                dynamicDict = expando as IDictionary<string, object>;
                                                dynamicDict.Add("ReportNo", prevReportNo = filmConsumptionReportRowInner.ReportNo);//set prevReportNo for next time
                                                dynamicDict.Add("ReportDate", filmConsumptionReportRowInner.Date);
                                                dynamicDict.Add("DateOfTest", filmConsumptionReportRowInner.DateOfTest);
                                                dynamicDict.Add("RTNo", filmConsumptionReportRowInner.RTNo);
                                                dynamicDict.Add("FreshCo 60", filmConsumptionReportRowInner.AreaInCo);
                                                dynamicDict.Add("FreshIr 192", filmConsumptionReportRowInner.AreaInIr);

                                                foreach (var row in allEnergies)
                                                {
                                                    if (row.ID == 1)
                                                    {
                                                        dynamicDict.Add("Repair" + (filmConsumptionReportRowInner.ReshootNo) + row.Name, repairAreaCo);
                                                        dynamicDict.Add("Reshoot" + (filmConsumptionReportRowInner.ReshootNo) + row.Name, reshootAreaCo);
                                                        dynamicDict.Add("Retake" + (filmConsumptionReportRowInner.ReshootNo) + row.Name, retakeAreaCo);
                                                        dynamicDict.Add("Checkshot" + (filmConsumptionReportRowInner.ReshootNo) + row.Name, checkshotAreaCo);
                                                    }
                                                    else if (row.ID == 2)
                                                    {
                                                        dynamicDict.Add("Repair" + (filmConsumptionReportRowInner.ReshootNo) + row.Name, repairAreaIr);
                                                        dynamicDict.Add("Reshoot" + (filmConsumptionReportRowInner.ReshootNo) + row.Name, reshootAreaIr);
                                                        dynamicDict.Add("Retake" + (filmConsumptionReportRowInner.ReshootNo) + row.Name, retakeAreaIr);
                                                        dynamicDict.Add("Checkshot" + (filmConsumptionReportRowInner.ReshootNo) + row.Name, checkshotAreaIr);
                                                        dynamicCastingHandledReports.Add(dynamicDict);
                                                    }
                                                }
                                            }
                                        }
                                    }

                                    expando = new ExpandoObject();
                                    var dynamicTotalDict = expando as IDictionary<string, object>;
                                    dynamicTotalDict.Add("FreshCo 60", Utilities.CalculateSum(dynamicCastingHandledReports, "FreshCo 60"));
                                    dynamicTotalDict.Add("FreshIr 192", Utilities.CalculateSum(dynamicCastingHandledReports, "FreshIr 192"));

                                    //Repair columns
                                    for (int i = 0; i < highestNoOfRepair; i++)
                                    {
                                        int rowIndex = 0;
                                        foreach (var row in allEnergies)
                                        {
                                            var colName = "Repair" + (i + 1) + row.Name;
                                            dynamicTotalDict.Add(colName, Utilities.CalculateSum(dynamicCastingHandledReports, colName));
                                            rowIndex++;
                                        }
                                    }

                                    //Reshoot columns
                                    for (int i = 0; i < highestNoOfRepair; i++)
                                    {
                                        int rowIndex = 0;
                                        foreach (var row in allEnergies)
                                        {
                                            var colName = "Reshoot" + (i + 1) + row.Name;
                                            dynamicTotalDict.Add(colName, Utilities.CalculateSum(dynamicCastingHandledReports, colName));
                                            rowIndex++;
                                        }
                                    }

                                    //Retake columns
                                    for (int i = 0; i < highestNoOfRepair; i++)
                                    {
                                        int rowIndex = 0;
                                        foreach (var row in allEnergies)
                                        {
                                            var colName = "Retake" + (i + 1) + row.Name;
                                            dynamicTotalDict.Add(colName, Utilities.CalculateSum(dynamicCastingHandledReports, colName));
                                            rowIndex++;
                                        }
                                    }

                                    //checkshot columns
                                    for (int i = 0; i < highestNoOfRepair; i++)
                                    {
                                        int rowIndex = 0;
                                        foreach (var row in allEnergies)
                                        {
                                            var colName = "Checkshot" + (i + 1) + row.Name;
                                            dynamicTotalDict.Add(colName, Utilities.CalculateSum(dynamicCastingHandledReports, colName));
                                            rowIndex++;
                                        }
                                    }

                                    dynamicCastingHandledReports.Add(dynamicTotalDict);
                                }
                            }
                        }

                        if (noOfInnerLoops == 0)
                        {
                            expando = new ExpandoObject();
                            var dynamicDict = expando as IDictionary<string, object>;

                            foreach (var filmConsumptionReportRowInner in filmConsumptionReportRows)
                            {
                                dynamicDict.Add("ReportNo", filmConsumptionReportRowInner.ReportNo); //set prevReportNo for next time
                                dynamicDict.Add("ReportDate", filmConsumptionReportRowInner.Date);
                                dynamicDict.Add("DateOfTest", filmConsumptionReportRowInner.DateOfTest);
                                dynamicDict.Add("RTNo", filmConsumptionReportRowInner.RTNo);
                                dynamicDict.Add("FreshCo 60", filmConsumptionReportRowInner.AreaInCo);
                                dynamicDict.Add("FreshIr 192", filmConsumptionReportRowInner.AreaInIr);
                                dynamicCastingHandledReports.Add(dynamicDict);
                            }

                            expando = new ExpandoObject();
                            dynamicDict = expando as IDictionary<string, object>;

                            dynamicDict.Add("FreshCo 60", Utilities.CalculateSum(dynamicCastingHandledReports, "FreshCo 60"));
                            dynamicDict.Add("FreshIr 192", Utilities.CalculateSum(dynamicCastingHandledReports, "FreshIr 192"));
                            dynamicCastingHandledReports.Add(dynamicDict);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Error("CastingHandledReportController->CastingHandledReportController-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, castingHandledReportRows = dynamicCastingHandledReports, gridHeaderColumns = gridHeaderColumns, message = CastingHandledReport.ErrorWhileLoadingCastingHandledReport });
            }

            _logger.Info("GetCastingHandledReport --> Dynamic list formation completed : " + DateTime.Now.ToString("dd-MM-yyy HH:mm:ss"));
            return Json(new { isSuccess = true, castingHandledReportRows = dynamicCastingHandledReports, gridHeaderColumns = gridHeaderColumns, message = CastingHandledReport.CastingHandledReportLoadedSuccessfully });
        }

        public JsonResult GetCastingHandledReportNew(int foundryId, DateTime fromDate, DateTime toDate)
        {
            List<FilmConsumptionReportRowViewModel> filmConsumptionReportRows = new List<FilmConsumptionReportRowViewModel>();
            List<GridColumn> gridHeaderColumns = new List<GridColumn>();

            var dynamicCastingHandledReports = new List<dynamic>();
            string weburl = url + string.Format("CastingHandledReport/GetCastingHandledReport?foundryId={0}&fromDate={1}&toDate={2}", foundryId,
                fromDate.ToString("yyyy/MM/dd"), toDate.ToString("yyyy/MM/dd"));
            try
            {
                _logger.Info("GetCastingHandledReport --> Query started : " + DateTime.Now.ToString("dd-MM-yyy HH:mm:ss"));
                HttpResponseMessage responseMessage = client.GetAsync(weburl).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    filmConsumptionReportRows = JsonConvert.DeserializeObject<List<FilmConsumptionReportRowViewModel>>(responseData);

                    _logger.Info("GetCastingHandledReport --> Query ended : " + DateTime.Now.ToString("dd-MM-yyy HH:mm:ss"));

                    if (filmConsumptionReportRows.Count > 0)
                    {

                        #region Grid Columns
                        GridColumn grdReportNo = new GridColumn { field = "ReportNo", headerText = "Report No", width = "150" };
                        GridColumn grdReportDate = new GridColumn { field = "ReportDate", headerText = "Report Date", width = "150" };
                        GridColumn grdDateOfTest = new GridColumn { field = "DateOfTest", headerText = "Date of Test", width = "150" };
                        GridColumn grdRTNo = new GridColumn { field = "RTNo", headerText = "RT No", width = "150" };

                        gridHeaderColumns.Add(grdReportNo);
                        gridHeaderColumns.Add(grdReportDate);
                        gridHeaderColumns.Add(grdDateOfTest);
                        gridHeaderColumns.Add(grdRTNo);
                        #endregion

                        #region # Sub header rows
                        dynamic expando = new ExpandoObject();
                        var dynamicDictSubHeaderRow = expando as IDictionary<string, object>;
                        dynamicDictSubHeaderRow.Add("ReportNo", "");//set prevReportNo for next time
                        dynamicDictSubHeaderRow.Add("ReportDate", "");
                        dynamicDictSubHeaderRow.Add("DateOfTest", "");
                        dynamicDictSubHeaderRow.Add("RTNo", "");
                        #endregion

                        int highestNoOfRepair = filmConsumptionReportRows.Select(p => p.ReshootNo).Max();

                        int rowIndexForFresh = 0;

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

                        foreach (var row in allEnergies)
                        {
                            var colName = "Fresh" + row.Name;
                            var colHeaderText = rowIndexForFresh == 0 ? "Fresh " : string.Empty;
                            GridColumn grdDynamicColumn = new GridColumn { field = colName, headerText = colHeaderText, width = "150" };
                            gridHeaderColumns.Add(grdDynamicColumn);
                            dynamicDictSubHeaderRow.Add(colName, row.Name);
                            rowIndexForFresh++;
                        }

                        //Repair columns
                        for (int i = 0; i < highestNoOfRepair; i++)
                        {
                            int rowIndex = 0;
                            foreach (var row in allEnergies)
                            {
                                #region # Repair columns
                                var colNameRepair = "Repair" + (i + 1) + row.Name;
                                var colHeaderTextRepair = rowIndex == 0 ? "Repair " + (i + 1) : string.Empty;
                                GridColumn grdDynamicColumnRepair = new GridColumn { field = colNameRepair, headerText = colHeaderTextRepair, width = "150" };
                                gridHeaderColumns.Add(grdDynamicColumnRepair);
                                dynamicDictSubHeaderRow.Add(colNameRepair, row.Name);
                                #endregion

                                #region # Reshoot columns
                                var colNameReshoot = "Reshoot" + (i + 1) + row.Name;
                                var colHeaderTextReshoot = rowIndex == 0 ? "Reshoot " + (i + 1) : string.Empty;
                                GridColumn grdDynamicColumnReshoot = new GridColumn { field = colNameReshoot, headerText = colHeaderTextReshoot, width = "150" };
                                gridHeaderColumns.Add(grdDynamicColumnReshoot);
                                dynamicDictSubHeaderRow.Add(colNameReshoot, row.Name);
                                #endregion

                                #region # Retake columns
                                var colNameRetake = "Retake" + (i + 1) + row.Name;
                                var colHeaderTextRetake = rowIndex == 0 ? "Retake " + (i + 1) : string.Empty;
                                GridColumn grdDynamicColumnRetake = new GridColumn { field = colNameRetake, headerText = colHeaderTextRetake, width = "150" };
                                gridHeaderColumns.Add(grdDynamicColumnRetake);
                                dynamicDictSubHeaderRow.Add(colNameRetake, row.Name);
                                #endregion

                                #region # Checkhot columns
                                var colNameCheckshot = "Checkshot" + (i + 1) + row.Name;
                                var colHeaderTextCheckshot = rowIndex == 0 ? "Checkshot " + (i + 1) : string.Empty;
                                GridColumn grdDynamicColumnCheckshot = new GridColumn { field = colNameCheckshot, headerText = colHeaderTextCheckshot, width = "150" };
                                gridHeaderColumns.Add(grdDynamicColumnCheckshot);
                                dynamicDictSubHeaderRow.Add(colNameCheckshot, row.Name);
                                #endregion

                                rowIndex++;
                            }
                        }
                        #region ### Commented

                        ////Reshoot columns
                        //for (int i = 0; i < highestNoOfRepair; i++)
                        //{
                        //    int rowIndex = 0;
                        //    foreach (var row in allEnergies)
                        //    {
                        //        var colName = "Reshoot" + (i + 1) + row.Name;
                        //        var colHeaderText = rowIndex == 0 ? "Reshoot " + (i + 1) : string.Empty;

                        //        GridColumn grdDynamicColumn = new GridColumn { field = colName, headerText = colHeaderText, width = "150" };
                        //        gridHeaderColumns.Add(grdDynamicColumn);
                        //        dynamicDictSubHeaderRow.Add(colName, row.Name);
                        //        rowIndex++;
                        //    }
                        //}

                        ////Retake columns
                        //for (int i = 0; i < highestNoOfRepair; i++)
                        //{
                        //    int rowIndex = 0;
                        //    foreach (var row in allEnergies)
                        //    {
                        //        var colName = "Retake" + (i + 1) + row.Name;
                        //        var colHeaderText = rowIndex == 0 ? "Retake " + (i + 1) : string.Empty;
                        //        GridColumn grdDynamicColumn = new GridColumn { field = colName, headerText = colHeaderText, width = "150" };
                        //        gridHeaderColumns.Add(grdDynamicColumn);
                        //        dynamicDictSubHeaderRow.Add(colName, row.Name);
                        //        rowIndex++;
                        //    }
                        //}

                        ////Retake columns
                        //for (int i = 0; i < highestNoOfRepair; i++)
                        //{
                        //    int rowIndex = 0;
                        //    foreach (var row in allEnergies)
                        //    {
                        //        var colName = "Checkshot" + (i + 1) + row.Name;
                        //        var colHeaderText = rowIndex == 0 ? "Checkshot " + (i + 1) : string.Empty;
                        //        GridColumn grdDynamicColumn = new GridColumn { field = colName, headerText = colHeaderText, width = "150" };
                        //        gridHeaderColumns.Add(grdDynamicColumn);
                        //        dynamicDictSubHeaderRow.Add(colName, row.Name);
                        //        rowIndex++;
                        //    }
                        //} 
                        #endregion

                        dynamicCastingHandledReports.Add(dynamicDictSubHeaderRow);

                        int countForInnerLoop = 0;
                        int noOfInnerLoops = filmConsumptionReportRows.Where(p => p.ReshootNo != 0).Count();
                        List<RGReportViewModel> rgReportList = new List<RGReportViewModel>();

                        expando = new ExpandoObject();

                        foreach (var filmConsumptionReportRow in filmConsumptionReportRows)
                        {
                            if (filmConsumptionReportRow.ReshootNo == 0)
                            {
                            }
                            else
                            {
                                #region Get RG Reports
                                List<RGReportViewModel> rgReports = new List<RGReportViewModel>();
                                string weburlGetRGReportsOnRtNoAndReshootNoForReportQuery = url + string.Format("CastingHandledReport/GetRGReportsOnRtNoAndReshootNoForReport?rtNo={0}&reshootNo={1}", filmConsumptionReportRow.RTNo,
                                                            (filmConsumptionReportRow.ReshootNo - 1));
                                try
                                {
                                    HttpResponseMessage responseMessageGetRGReportsOnRtNoAndReshootNoForReportQuery = client.GetAsync(weburlGetRGReportsOnRtNoAndReshootNoForReportQuery).Result;
                                    if (responseMessage.IsSuccessStatusCode)
                                    {
                                        var responseGetRGReportsOnRtNoAndReshootNoForReportQuery = responseMessageGetRGReportsOnRtNoAndReshootNoForReportQuery.Content.ReadAsStringAsync().Result;
                                        rgReports = JsonConvert.DeserializeObject<List<RGReportViewModel>>(responseGetRGReportsOnRtNoAndReshootNoForReportQuery);
                                        rgReportList.AddRange(rgReports);
                                    }
                                }
                                catch (System.Net.Sockets.SocketException ex)
                                {
                                    throw;
                                }
                                #endregion

                                countForInnerLoop++;

                                if (noOfInnerLoops == countForInnerLoop)
                                {
                                    foreach (var filmConsumptionReportRowInner in filmConsumptionReportRows)
                                    {
                                        string prevReportNo = "";
                                        expando = new ExpandoObject();
                                        var dynamicDict = expando as IDictionary<string, object>;
                                        string prevEnergy = String.Empty;

                                        if (filmConsumptionReportRowInner.ReportNo != prevReportNo)
                                        {
                                            if (filmConsumptionReportRowInner.ReshootNo == 0)
                                            {
                                                dynamicDict.Add("ReportNo", prevReportNo = filmConsumptionReportRowInner.ReportNo);//set prevReportNo for next time
                                                dynamicDict.Add("ReportDate", filmConsumptionReportRowInner.Date);
                                                dynamicDict.Add("DateOfTest", filmConsumptionReportRowInner.DateOfTest);
                                                dynamicDict.Add("RTNo", filmConsumptionReportRowInner.RTNo);
                                                dynamicDict.Add("FreshCo 60", filmConsumptionReportRowInner.AreaInCo);
                                                dynamicDict.Add("FreshIr 192", filmConsumptionReportRowInner.AreaInIr);

                                                dynamicCastingHandledReports.Add(dynamicDict);
                                            }
                                            else
                                            {
                                                RGReportViewModel rgReport = rgReportList.Where(p => p.RTNo == filmConsumptionReportRowInner.RTNo &&
                                                        p.ReshootNo == (filmConsumptionReportRowInner.ReshootNo - 1)).FirstOrDefault();
                                                float repairAreaCo = 0;
                                                float reshootAreaCo = 0;
                                                float retakeAreaCo = 0;
                                                float checkshotAreaCo = 0;
                                                float repairAreaIr = 0;
                                                float reshootAreaIr = 0;
                                                float retakeAreaIr = 0;
                                                float checkshotAreaIr = 0;

                                                if (rgReport != null)
                                                {
                                                    foreach (RGReportRowViewModel reportRow in rgReport.RGReportRows)
                                                    {
                                                        if (reportRow.RemarkID == 1)
                                                        {
                                                            if (reportRow.EnergyID == 1)
                                                                repairAreaCo += reportRow.FilmSize.Area * reportRow.FilmCount;
                                                            else
                                                                repairAreaIr += reportRow.FilmSize.Area * reportRow.FilmCount;
                                                        }
                                                        else if (reportRow.RemarkID == 3)
                                                        {
                                                            if (reportRow.EnergyID == 1)
                                                                reshootAreaCo += reportRow.FilmSize.Area * reportRow.FilmCount;
                                                            else
                                                                reshootAreaIr += reportRow.FilmSize.Area * reportRow.FilmCount;
                                                        }
                                                        else if (reportRow.RemarkID == 4)
                                                        {
                                                            if (reportRow.EnergyID == 1)
                                                                retakeAreaCo += reportRow.FilmSize.Area * reportRow.FilmCount;
                                                            else
                                                                retakeAreaIr += reportRow.FilmSize.Area * reportRow.FilmCount;
                                                        }
                                                        else if (reportRow.RemarkID == 5)
                                                        {
                                                            if (reportRow.EnergyID == 1)
                                                                checkshotAreaCo += reportRow.FilmSize.Area * reportRow.FilmCount;
                                                            else
                                                                checkshotAreaIr += reportRow.FilmSize.Area * reportRow.FilmCount;
                                                        }
                                                    }
                                                }

                                                expando = new ExpandoObject();
                                                dynamicDict = expando as IDictionary<string, object>;
                                                dynamicDict.Add("ReportNo", prevReportNo = filmConsumptionReportRowInner.ReportNo);//set prevReportNo for next time
                                                dynamicDict.Add("ReportDate", filmConsumptionReportRowInner.Date);
                                                dynamicDict.Add("DateOfTest", filmConsumptionReportRowInner.DateOfTest);
                                                dynamicDict.Add("RTNo", filmConsumptionReportRowInner.RTNo);
                                                dynamicDict.Add("FreshCo 60", filmConsumptionReportRowInner.AreaInCo);
                                                dynamicDict.Add("FreshIr 192", filmConsumptionReportRowInner.AreaInIr);

                                                foreach (var row in allEnergies)
                                                {
                                                    if (row.ID == 1)
                                                    {
                                                        dynamicDict.Add("Repair" + (filmConsumptionReportRowInner.ReshootNo) + row.Name, repairAreaCo);
                                                        dynamicDict.Add("Reshoot" + (filmConsumptionReportRowInner.ReshootNo) + row.Name, reshootAreaCo);
                                                        dynamicDict.Add("Retake" + (filmConsumptionReportRowInner.ReshootNo) + row.Name, retakeAreaCo);
                                                        dynamicDict.Add("Checkshot" + (filmConsumptionReportRowInner.ReshootNo) + row.Name, checkshotAreaCo);
                                                    }
                                                    else if (row.ID == 2)
                                                    {
                                                        dynamicDict.Add("Repair" + (filmConsumptionReportRowInner.ReshootNo) + row.Name, repairAreaIr);
                                                        dynamicDict.Add("Reshoot" + (filmConsumptionReportRowInner.ReshootNo) + row.Name, reshootAreaIr);
                                                        dynamicDict.Add("Retake" + (filmConsumptionReportRowInner.ReshootNo) + row.Name, retakeAreaIr);
                                                        dynamicDict.Add("Checkshot" + (filmConsumptionReportRowInner.ReshootNo) + row.Name, checkshotAreaIr);
                                                        dynamicCastingHandledReports.Add(dynamicDict);
                                                    }
                                                }
                                            }
                                        }
                                    }

                                    expando = new ExpandoObject();
                                    var dynamicTotalDict = expando as IDictionary<string, object>;
                                    dynamicTotalDict.Add("FreshCo 60", Utilities.CalculateSum(dynamicCastingHandledReports, "FreshCo 60"));
                                    dynamicTotalDict.Add("FreshIr 192", Utilities.CalculateSum(dynamicCastingHandledReports, "FreshIr 192"));

                                    //Repair columns
                                    for (int i = 0; i < highestNoOfRepair; i++)
                                    {
                                        int rowIndex = 0;
                                        foreach (var row in allEnergies)
                                        {
                                            var colNameRepair = "Repair" + (i + 1) + row.Name;
                                            dynamicTotalDict.Add(colNameRepair, Utilities.CalculateSum(dynamicCastingHandledReports, colNameRepair));

                                            var colNameReshoot = "Reshoot" + (i + 1) + row.Name;
                                            dynamicTotalDict.Add(colNameReshoot, Utilities.CalculateSum(dynamicCastingHandledReports, colNameReshoot));

                                            var colNameRetake = "Retake" + (i + 1) + row.Name;
                                            dynamicTotalDict.Add(colNameRetake, Utilities.CalculateSum(dynamicCastingHandledReports, colNameRetake));

                                            var colNameCheckshot = "Checkshot" + (i + 1) + row.Name;
                                            dynamicTotalDict.Add(colNameCheckshot, Utilities.CalculateSum(dynamicCastingHandledReports, colNameCheckshot));
                                            rowIndex++;
                                        }
                                    }

                                    #region ### Commented
                                    ////Reshoot columns
                                    //for (int i = 0; i < highestNoOfRepair; i++)
                                    //{
                                    //    int rowIndex = 0;
                                    //    foreach (var row in allEnergies)
                                    //    {
                                    //        var colName = "Reshoot" + (i + 1) + row.Name;
                                    //        dynamicTotalDict.Add(colName, Utilities.CalculateSum(dynamicCastingHandledReports, colName));
                                    //        rowIndex++;
                                    //    }
                                    //}

                                    ////Retake columns
                                    //for (int i = 0; i < highestNoOfRepair; i++)
                                    //{
                                    //    int rowIndex = 0;
                                    //    foreach (var row in allEnergies)
                                    //    {
                                    //        var colName = "Retake" + (i + 1) + row.Name;
                                    //        dynamicTotalDict.Add(colName, Utilities.CalculateSum(dynamicCastingHandledReports, colName));
                                    //        rowIndex++;
                                    //    }
                                    //}

                                    ////checkshot columns
                                    //for (int i = 0; i < highestNoOfRepair; i++)
                                    //{
                                    //    int rowIndex = 0;
                                    //    foreach (var row in allEnergies)
                                    //    {
                                    //        var colName = "Checkshot" + (i + 1) + row.Name;
                                    //        dynamicTotalDict.Add(colName, Utilities.CalculateSum(dynamicCastingHandledReports, colName));
                                    //        rowIndex++;
                                    //    }
                                    //} 
                                    #endregion

                                    dynamicCastingHandledReports.Add(dynamicTotalDict);
                                }
                            }
                        }

                        if (noOfInnerLoops == 0)
                        {
                            expando = new ExpandoObject();
                            var dynamicDict = expando as IDictionary<string, object>;

                            foreach (var filmConsumptionReportRowInner in filmConsumptionReportRows)
                            {
                                dynamicDict.Add("ReportNo", filmConsumptionReportRowInner.ReportNo); //set prevReportNo for next time
                                dynamicDict.Add("ReportDate", filmConsumptionReportRowInner.Date);
                                dynamicDict.Add("DateOfTest", filmConsumptionReportRowInner.DateOfTest);
                                dynamicDict.Add("RTNo", filmConsumptionReportRowInner.RTNo);
                                dynamicDict.Add("FreshCo 60", filmConsumptionReportRowInner.AreaInCo);
                                dynamicDict.Add("FreshIr 192", filmConsumptionReportRowInner.AreaInIr);
                                dynamicCastingHandledReports.Add(dynamicDict);
                            }

                            expando = new ExpandoObject();
                            dynamicDict = expando as IDictionary<string, object>;

                            dynamicDict.Add("FreshCo 60", Utilities.CalculateSum(dynamicCastingHandledReports, "FreshCo 60"));
                            dynamicDict.Add("FreshIr 192", Utilities.CalculateSum(dynamicCastingHandledReports, "FreshIr 192"));
                            dynamicCastingHandledReports.Add(dynamicDict);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Error("CastingHandledReportController->CastingHandledReportController-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, castingHandledReportRows = dynamicCastingHandledReports, gridHeaderColumns = gridHeaderColumns, message = CastingHandledReport.ErrorWhileLoadingCastingHandledReport });
            }

            _logger.Info("GetCastingHandledReport --> Dynamic list formation completed : " + DateTime.Now.ToString("dd-MM-yyy HH:mm:ss"));
            return Json(new { isSuccess = true, castingHandledReportRows = dynamicCastingHandledReports, gridHeaderColumns = gridHeaderColumns, message = CastingHandledReport.CastingHandledReportLoadedSuccessfully });
        }
    }
}
