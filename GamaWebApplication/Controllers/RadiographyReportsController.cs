using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using Gama_Model.ViewModel;
using Gama_Utilities.Resources;
using Gama_Utilities.Utility;
using GamaWebApplication.Utility;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using WordDocumentGenerator.Library;
using System.IO;
using System.Dynamic;
using System.Web;
using Microsoft.AspNetCore.StaticFiles;
using GamaWebApplication.Helpers;
using GamaWebApplication.Filters;
using System.Data;
using System.Threading;

namespace GamaWebApplication.Controllers
{
    [SessionTimeout]
    public class RadiographyReportsController : Controller
    {
        HttpClient client;
        string url = string.Empty;
        private readonly IConfiguration config;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(RadiographyReportsController));

        public RadiographyReportsController(IConfiguration configuration)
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

        public JsonResult GetRGReportsByDate(int foundryId, DateTime fromDate, DateTime toDate, string rtNo = "", string heatNo = "", int? coverageId = -1)
        {
            List<RGReportViewModel> rgReportsViewModel = new List<RGReportViewModel>();
            UserViewModel userViewModel = Utilities.GetUserDetailsFromUserClaims(HttpContext);

            string weburl = url + string.Format("RGReport/GetRGReportsByDate?foundryId={0}&userId={1}&fromDate={2}&toDate={3}&rtNo={4}&heatNo={5}&coverageId={6}", foundryId,
                userViewModel.UserId, fromDate.ToString("yyyy/MM/dd"), toDate.ToString("yyyy/MM/dd"), rtNo, heatNo, coverageId);
            try
            {
                HttpResponseMessage responseMessage = client.GetAsync(weburl).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    rgReportsViewModel = JsonConvert.DeserializeObject<List<RGReportViewModel>>(responseData);
                }
                else
                {
                    _logger.Error("RadiographyReportsController->GetRGReportsByDate-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = RadiographyReport.ErrorWhileLoadingRadiographyReport });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("RadiographyReportsController->GetRGReportsByDate-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = RadiographyReport.ErrorWhileLoadingRadiographyReport });
            }

            return Json(new { isSuccess = true, rgReportsViewModel = rgReportsViewModel, message = RadiographyReport.RadiographyReportDetailsLoadedSuccessfully });
        }

        [HttpDelete]
        public async Task<JsonResult> DeleteRGReport(int rgReportId)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "RGReport?rgReportId=" + rgReportId;

                responseMessage = await client.DeleteAsync(weburl);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = RadiographyReport.RadiographyReportDeletedSuccessfully });
                else
                {
                    _logger.Error("RadiographyReportsController->DeleteRGReport-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = RadiographyReport.ErrorWhileDeletingRadiographyReport });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("RadiographyReportsController->DeleteRGReport-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = RadiographyReport.ErrorWhileDeletingRadiographyReport });
            }
        }

        public FileStreamResult PrintOperation(int rgReportId, bool isFilmSizeInCms)
        {
            RGReportViewModel rgReport = new RGReportViewModel();

            string weburl = url + string.Format("RGReport/GetRGReport?rgReportId={0}", rgReportId);

            try
            {
                HttpResponseMessage responseMessage = client.GetAsync(weburl).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    rgReport = JsonConvert.DeserializeObject<RGReportViewModel>(responseData);

                    if (rgReport.StatusID == 2)
                    {
                        if (rgReport.RGReportRows.SelectMany(p => p.Classifications).Count() > 0)
                            rgReport.Status.Status = "CASTING ACCEPTABLE AS PER LEVEL " + rgReport.RGReportRows.SelectMany(p => p.Classifications.Split(',')).Where(m => !string.IsNullOrEmpty(m)).Select(int.Parse).Max();
                        else
                            rgReport.Status.Status = "CASTING ACCEPTABLE AS PER LEVEL 1";
                    }
                    var reportTemplate = rgReport.FixedPattern.Customer.Foundry.ReportTemplate;

                    var generationInfo = GetDocumentGenerationInfo("RGReportGenerator", "1.0", rgReport,
                                                reportTemplate, false);

                    var IsFilmSizeInCms = Convert.ToBoolean(isFilmSizeInCms);

                    var sampleDocumentGenerator = new RGReportGenerator(generationInfo);

                    string fileName = "RadiographyReportTemplate_Out" + DateTime.Now.ToString("ddMMyyyy_HHmmss") + ".docx";
                    sampleDocumentGenerator.IsFilmSizeInCms = IsFilmSizeInCms;

                    byte[] result = sampleDocumentGenerator.GenerateDocument();
                    var filePath = WriteOutputToFile(fileName, result);

                    using (var wordDocument = WordprocessingDocument.Open(filePath, true))
                    {
                        wordDocument.ChangeDocumentType(WordprocessingDocumentType.Document);
                        var mainDocumentPart = wordDocument.MainDocumentPart;
                        var document = mainDocumentPart.Document;
                        // Clean up: The user will appreciate a clean document!
                        var helper = new OpenXmlHelper(DocumentGenerationInfo.NamespaceUri);
                        helper.RemoveContentControlsAndKeepContents(document);
                        document.Save();
                    }

                    string contentType = "";

                    //download the file to the user 
                    if (System.IO.File.Exists(filePath))
                    {
                        new FileExtensionContentTypeProvider().TryGetContentType(fileName, out contentType);
                        var stream = System.IO.File.OpenRead(filePath);
                        FileStreamResult oResult = new FileStreamResult(stream, contentType);
                        oResult.FileDownloadName = "ReportNo" + rgReport.ReportNo + ".docx"; ;
                        return oResult;
                    }
                    else
                    {
                        _logger.Error("RadiographyReportsController->PrintOperation-> Exception : File does not exist in the server!");
                        throw new System.InvalidOperationException("Error while Downloading the Report!!");
                    }
                }
                else
                {
                    _logger.Error("RadiographyReportsController->PrintOperation-> Exception : " + responseMessage.ReasonPhrase);
                    throw new System.InvalidOperationException("Error while Downloading the Report!!");
                }
            }
            catch (Exception ex)
            {
                _logger.Error("RadiographyReportsController->PrintOperation-> Exception : " + Logging.GetFullException(ex));
                throw new System.InvalidOperationException("Error while Downloading the Report!!");
            }
        }

        /// <summary>
        /// Gets the document generation info.
        /// </summary>
        /// <param name="docType">Type of the doc.</param>
        /// <param name="docVersion">The doc version.</param>
        /// <param name="dataContext">The data context.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <param name="useDataBoundControls">if set to <c>true</c> [use data bound controls].</param>
        /// <returns></returns>
        private DocumentGenerationInfo GetDocumentGenerationInfo(string docType, string docVersion, object dataContext, string fileName, bool useDataBoundControls)
        {
            string fileLocation = config.GetSection("ReportTemplatesPath").Value;
            var generationInfo = new DocumentGenerationInfo();
            generationInfo.Metadata = new DocumentMetadata() { DocumentType = docType, DocumentVersion = docVersion };
            generationInfo.DataContext = dataContext;
            generationInfo.TemplateData = System.IO.File.ReadAllBytes(fileLocation + fileName);
            generationInfo.IsDataBoundControls = useDataBoundControls;
            return generationInfo;
        }

        /// <summary>
        /// Writes the output to file.
        /// </summary>
        /// <param name="fileName">Name of the file.</param>
        /// <param name="fileContents">The file contents.</param>
        private string WriteOutputToFile(string fileName, byte[] fileContents)
        {
            if (fileContents != null)
            {
                string fileLocation = config.GetSection("GeneratedReportsPath").Value;
                string FullPath = System.IO.Path.Combine(fileLocation, fileName);
                System.IO.File.WriteAllBytes(FullPath, fileContents);
                return FullPath;
            }

            return "";
        }

        public FileStreamResult PrintFinalRTReport(string rtNo, bool isFilmSizeInCms, bool isOnlyRepairs, string reportTemplateName)
        {
            FinalRTReportViewModel rgReport = new FinalRTReportViewModel();

            string weburl = url + string.Format("RGReport/GetFinalRTReport?rtNo={0}&filter={1}", rtNo, isOnlyRepairs ? "True" : "False");

            try
            {
                HttpResponseMessage responseMessage = client.GetAsync(weburl).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    rgReport = JsonConvert.DeserializeObject<FinalRTReportViewModel>(responseData);

                    DocumentGenerationInfo generationInfo = GetDocumentGenerationInfo("FinalRGReportGenerator", "1.0", rgReport,
                                                           reportTemplateName, false);

                    var IsFilmSizeInCms = Convert.ToBoolean(isFilmSizeInCms);

                    FinalRGReportGenerator sampleDocumentGenerator = new FinalRGReportGenerator(generationInfo);

                    string fileName = "RadiographyReportTemplate_Out" + DateTime.Now.ToString("ddMMyyyy_HHmmss") + ".docx";
                    sampleDocumentGenerator.IsFilmSizeInCms = IsFilmSizeInCms;

                    byte[] result = sampleDocumentGenerator.GenerateDocument();
                    var filePath = WriteOutputToFile(fileName, result);

                    using (var wordDocument = WordprocessingDocument.Open(filePath, true))
                    {
                        wordDocument.ChangeDocumentType(WordprocessingDocumentType.Document);
                        var mainDocumentPart = wordDocument.MainDocumentPart;
                        var document = mainDocumentPart.Document;
                        // Clean up: The user will appreciate a clean document!
                        var helper = new OpenXmlHelper(DocumentGenerationInfo.NamespaceUri);
                        helper.RemoveContentControlsAndKeepContents(document);
                        document.Save();
                    }

                    string contentType = "";

                    //download the file to the user 
                    if (System.IO.File.Exists(filePath))
                    {
                        new FileExtensionContentTypeProvider().TryGetContentType(fileName, out contentType);
                        var stream = System.IO.File.OpenRead(filePath);
                        FileStreamResult oResult = new FileStreamResult(stream, contentType);
                        oResult.FileDownloadName = "RTNo" + rgReport.RTNo + ".docx";
                        return oResult;
                    }
                    else
                    {
                        _logger.Error("RadiographyReportsController->PrintFinalRTReport-> Exception : File does not exist in the server!");
                        throw new System.InvalidOperationException("Error while downloading the final RT Report!!");
                    }
                }
                else
                {
                    _logger.Error("RadiographyReportsController->PrintFinalRTReport-> Exception : " + responseMessage.ReasonPhrase);
                    throw new System.InvalidOperationException("Error while downloading the final RT Report!!");
                }
            }
            catch (Exception ex)
            {
                _logger.Error("RadiographyReportsController->PrintFinalRTReport-> Exception : " + Logging.GetFullException(ex));
                throw new System.InvalidOperationException("Error while downloading the final RT Report!!");
            }
        }

        public FileStreamResult DummyAddressStickerReport(string strFPNo, int coverageId, string rtNo, string cellNo)
        {
            List<DummyAddressStickerRowViewModel> dummyAddressStickerRowViewModel = new List<DummyAddressStickerRowViewModel>();

            string weburl = url + string.Format("RGReport/GetDummyAddressStickers?fixedPatternNo={0}&strCoverage={1}&rtNo={2}&cellNo={3}", strFPNo, coverageId, rtNo, cellNo);

            try
            {
                HttpResponseMessage responseMessage = client.GetAsync(weburl).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    dummyAddressStickerRowViewModel = JsonConvert.DeserializeObject<List<DummyAddressStickerRowViewModel>>(responseData);

                    var generationInfo = GetDocumentGenerationInfo("DummyAddressStickerGenerator", "1.0", dummyAddressStickerRowViewModel,
                            "AddressLabels_Dummy.docx", false);

                    var addressStickerGenerator = new DummyAddressStickerGenerator(generationInfo);

                    byte[] result = addressStickerGenerator.GenerateDocument();
                    string fileName = "CornerStickersReport" + DateTime.Now.ToString("ddMMyyyy_HHmmss") + ".docx";
                    var filePath = WriteOutputToFile(fileName, result);

                    using (var wordDocument = WordprocessingDocument.Open(filePath, true))
                    {
                        wordDocument.ChangeDocumentType(WordprocessingDocumentType.Document);
                        var mainDocumentPart = wordDocument.MainDocumentPart;
                        var document = mainDocumentPart.Document;
                        // Clean up: The user will appreciate a clean document!
                        var helper = new OpenXmlHelper(DocumentGenerationInfo.NamespaceUri);
                        helper.RemoveContentControlsAndKeepContents(document);
                        document.Save();
                    }

                    string contentType = "";

                    //download the file to the user 
                    if (System.IO.File.Exists(filePath))
                    {
                        new FileExtensionContentTypeProvider().TryGetContentType(fileName, out contentType);
                        var stream = System.IO.File.OpenRead(filePath);
                        FileStreamResult oResult = new FileStreamResult(stream, contentType);
                        oResult.FileDownloadName = "CornerStickersReport.docx";
                        return oResult;
                    }
                    else
                    {
                        _logger.Error("RadiographyReportsController->DummyAddressStickerReport-> Exception: File does not exist in the server! ");
                        throw new System.InvalidOperationException("Error while downloading the Dummy Address Stickers!!");
                    }
                }
                else
                {
                    _logger.Error("RadiographyReportsController->DummyAddressStickerReport-> Exception : " + responseMessage.ReasonPhrase);
                    throw new System.InvalidOperationException("Error while downloading the Dummy Address Stickers!!");
                }
            }
            catch (Exception ex)
            {
                _logger.Error("RadiographyReportsController->DummyAddressStickerReport-> Exception : " + Logging.GetFullException(ex));
                throw new System.InvalidOperationException("Error while downloading the Dummy Address Stickers!!");
            }
        }

        public JsonResult GetExcelRGReport(int rgReportId, bool isFilmSizeInCms)
        {
            RGReportViewModel rgReport = new RGReportViewModel();
            string weburl = url + string.Format("RGReport/GetRGReport?rgReportId={0}", rgReportId);
            List<GridColumn> gridHeaderColumns = new List<GridColumn>();
            string reportNumberToDownload = string.Empty;
            var dynamicExcelRGReport = new List<dynamic>();

            try
            {
                HttpResponseMessage responseMessage = client.GetAsync(weburl).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    rgReport = JsonConvert.DeserializeObject<RGReportViewModel>(responseData);

                    #region Grid Columns
                    GridColumn grdSlNo = new GridColumn { field = "SlNo", headerText = "SlNo", width = "150" };
                    GridColumn grdLocation = new GridColumn { field = "Location", headerText = "Location", width = "150" };
                    GridColumn grdThickness = new GridColumn { field = "Thickness", headerText = "Thickness", width = "150" };
                    GridColumn grdSFD = new GridColumn { field = "SFD", headerText = "SFD", width = "150" };
                    GridColumn grdIQIDesignation = new GridColumn { field = "IQI Designation", headerText = "IQI Designation", width = "150" };
                    GridColumn grdIQISensitivity = new GridColumn { field = "IQI Sensitivity", headerText = "IQI Sensitivity", width = "150" };
                    GridColumn grdDensity = new GridColumn { field = "Density", headerText = "Density", width = "150" };
                    GridColumn grdFilmSize = new GridColumn { field = "FilmSize", headerText = "FilmSize", width = "150" };
                    GridColumn grdObservations = new GridColumn { field = "Observations", headerText = "Observations", width = "150" };
                    GridColumn grdClassifactions = new GridColumn { field = "Classifactions", headerText = "Classifactions", width = "150" };
                    GridColumn grdRemarks = new GridColumn { field = "Remarks", headerText = "Remarks", width = "150" };
                    GridColumn grdReportNo = new GridColumn { field = "ReportNo", headerText = "ReportNo", width = "150" };
                    GridColumn grdReportDate = new GridColumn { field = "ReportDate", headerText = "ReportDate", width = "150" };
                    GridColumn grdFilm = new GridColumn { field = "Film", headerText = "Film", width = "150" };
                    GridColumn grdRTNo = new GridColumn { field = "RTNO", headerText = "RTNO", width = "150" };
                    GridColumn grdFPNO = new GridColumn { field = "FPNO", headerText = "FPNO", width = "150" };
                    GridColumn grdHEATNO = new GridColumn { field = "HEATNO", headerText = "HEATNO", width = "150" };
                    GridColumn grdDateOfTest = new GridColumn { field = "DateOfTest", headerText = "DateOfTest", width = "150" };
                    GridColumn grdLeadScreenFront = new GridColumn { field = "LeadScreenFront", headerText = "LeadScreenFront", width = "150" };
                    GridColumn grdLeadScreenBack = new GridColumn { field = "LeadScreenBack", headerText = "LeadScreenBack", width = "150" };
                    GridColumn grdViewing = new GridColumn { field = "Viewing", headerText = "Viewing", width = "150" };
                    GridColumn grdSource = new GridColumn { field = "Source", headerText = "Source", width = "150" };
                    GridColumn grdSourceSize = new GridColumn { field = "SourceSize", headerText = "SourceSize", width = "150" };
                    GridColumn grdCoverage = new GridColumn { field = "Coverage", headerText = "Coverage", width = "150" };
                    GridColumn grdProcedureReference = new GridColumn { field = "ProcedureReference", headerText = "ProcedureReference", width = "150" };
                    GridColumn grdAcceptanceAsper = new GridColumn { field = "AcceptanceAsper", headerText = "AcceptanceAsper", width = "150" };
                    GridColumn grdTotalNoOfFilms = new GridColumn { field = "STotalNoOfFilmsFD", headerText = "TotalNoOfFilms", width = "150" };

                    gridHeaderColumns.Add(grdSlNo);
                    gridHeaderColumns.Add(grdLocation);
                    gridHeaderColumns.Add(grdThickness);
                    gridHeaderColumns.Add(grdIQIDesignation);
                    gridHeaderColumns.Add(grdIQISensitivity);
                    gridHeaderColumns.Add(grdDensity);
                    gridHeaderColumns.Add(grdFilmSize);
                    gridHeaderColumns.Add(grdObservations);
                    gridHeaderColumns.Add(grdClassifactions);
                    gridHeaderColumns.Add(grdRemarks);
                    gridHeaderColumns.Add(grdReportNo);
                    gridHeaderColumns.Add(grdReportDate);
                    gridHeaderColumns.Add(grdFilm);
                    gridHeaderColumns.Add(grdRTNo);
                    gridHeaderColumns.Add(grdFPNO);
                    gridHeaderColumns.Add(grdHEATNO);
                    gridHeaderColumns.Add(grdDateOfTest);
                    gridHeaderColumns.Add(grdLeadScreenFront);
                    gridHeaderColumns.Add(grdLeadScreenBack);
                    gridHeaderColumns.Add(grdViewing);
                    gridHeaderColumns.Add(grdSource);
                    gridHeaderColumns.Add(grdSourceSize);
                    gridHeaderColumns.Add(grdCoverage);
                    gridHeaderColumns.Add(grdProcedureReference);
                    gridHeaderColumns.Add(grdAcceptanceAsper);
                    gridHeaderColumns.Add(grdTotalNoOfFilms);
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

                    foreach (var row in allEnergies)
                    {
                        var colName = row.Name.Replace(" ", "") + "Area";
                        GridColumn grdDynamicColumn = new GridColumn { field = colName, headerText = colName, width = "150" };
                        gridHeaderColumns.Add(grdDynamicColumn);
                    }

                    GridColumn grdIr192_Co60Strength = new GridColumn { field = "Ir192_Co60Strength", headerText = "Ir192_Co60 Strength", width = "150" };
                    gridHeaderColumns.Add(grdIr192_Co60Strength);

                    var totalFilmCount = rgReport.RGReportRows.Sum(p => p.FilmCount);
                    reportNumberToDownload = rgReport.ReportNo;

                    foreach (RGReportRowViewModel row in rgReport.RGReportRows.OrderBy(s => s.SlNo))
                    {
                        dynamic expando = new ExpandoObject();
                        var dynamicDict = expando as IDictionary<string, object>;
                        dynamicDict.Add("SlNo", row.SlNo);
                        dynamicDict.Add("Location", row.LocationAndSegment ?? string.Empty);
                        dynamicDict.Add("Thickness", row.ThicknessRange);
                        dynamicDict.Add("SFD", row.SFD);
                        dynamicDict.Add("IQI Designation", row.Designation ?? string.Empty);
                        dynamicDict.Add("IQI Sensitivity", row.Sensitivity ?? string.Empty);
                        dynamicDict.Add("Density", row.Density ?? string.Empty);
                        if (!isFilmSizeInCms)
                            dynamicDict.Add("FilmSize", row.FilmCount > 1 ? (row.FilmSizeString + "X" + row.FilmCount ?? string.Empty) : (row.FilmSizeString ?? string.Empty));
                        else
                            dynamicDict.Add("FilmSize", row.FilmCount > 1 ? (row.FilmSizeStringInCms + "X" + row.FilmCount ?? string.Empty) : (row.FilmSizeStringInCms ?? string.Empty));
                        dynamicDict.Add("Observations", row.Findings ?? string.Empty);
                        dynamicDict.Add("Classifactions", row.Classifications ?? string.Empty);
                        dynamicDict.Add("Remarks", row.RemarkText ?? string.Empty);
                        dynamicDict.Add("ReportNo", rgReport.ReportNo ?? string.Empty);
                        dynamicDict.Add("ReportDate", rgReport.ReportDate.ToString("dd/MM/yyyy"));
                        dynamicDict.Add("Film", rgReport.Film ?? string.Empty);
                        dynamicDict.Add("RTNO", rgReport.RTNo ?? string.Empty);
                        dynamicDict.Add("FPNO", rgReport.FixedPattern != null ? rgReport.FixedPattern.FPNo : string.Empty);
                        dynamicDict.Add("HEATNO", rgReport.HeatNo ?? string.Empty);
                        dynamicDict.Add("DateOfTest", rgReport.DateOfTest.ToString("dd/MM/yyyy"));
                        dynamicDict.Add("LeadScreenFront", rgReport.LeadScreen);
                        dynamicDict.Add("LeadScreenBack", rgReport.LeadScreenBack);
                        #region # Sankaran sir told to change this on 26/04/2022
                        //dynamicDict.Add("Film", rgReport.Film ?? string.Empty);
                        //dynamicDict.Add("Viewing", rgReport.Viewing ?? string.Empty);
                        //dynamicDict.Add("Source", rgReport.Source ?? string.Empty);
                        //dynamicDict.Add("SourceSize", rgReport.SourceSize ?? string.Empty); 
                        dynamicDict.Add("Viewing", row.FilmCount > 1 ? "Double" : "Single");
                        dynamicDict.Add("Source", row.EnergyID == 1 ? "Co 60" : "Ir 192");
                        dynamicDict.Add("SourceSize", row.EnergyID == 1 ? "3.2 mm x 3.5 mm" : "2.7 mm x 1.2 mm");
                        #endregion
                        dynamicDict.Add("Coverage", rgReport.Coverage != null ? rgReport.Coverage.CoverageName : string.Empty);
                        dynamicDict.Add("ProcedureReference", rgReport.ProcedureRef ?? string.Empty);
                        dynamicDict.Add("AcceptanceAsper", rgReport.AcceptanceAsPer ?? string.Empty);
                        dynamicDict.Add("TotalNoOfFilms", row.FilmCount);    //totalFilmCount;                        

                        foreach (var en in allEnergies)
                        {
                            if (!isFilmSizeInCms)
                            {
                                dynamicDict.Add(en.Name.Replace(" ", "") + "Area", rgReport.RGReportRows
                                    .Where(p => p.EnergyID == en.ID &&
                                                //  p.RemarkText != "RETAKE" &&
                                                p.SlNo == row.SlNo)
                                    .Sum(p => p.FilmSize.Area * p.FilmCount));
                            }
                            else
                            {
                                dynamicDict.Add(en.Name.Replace(" ", "") + "Area", rgReport.RGReportRows
                                   .Where(p => p.EnergyID == en.ID &&
                                               //  p.RemarkText != "RETAKE" &&
                                               p.SlNo == row.SlNo)
                                   .Sum(p => p.FilmSize.AreaInCms * p.FilmCount));
                            }
                        }

                        dynamicDict.Add("Ir192_Co60Strength", rgReport.Strength ?? string.Empty);

                        dynamicExcelRGReport.Add(dynamicDict);
                    }
                }
                else
                {
                    _logger.Error("RadiographyReportsController->GetExcelRGReport-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = RadiographyReport.ErrorWhileLoadingRadiographyReport });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("RadiographyReportsController->GetExcelRGReport-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = RadiographyReport.ErrorWhileLoadingRadiographyReport });
            }

            return Json(new { isSuccess = true, excelRGReport = dynamicExcelRGReport, gridHeaderColumns = gridHeaderColumns, excelFileName = "Report No " + reportNumberToDownload, message = RadiographyReport.RadiographyReportDetailsLoadedSuccessfully });
        }

        public FileStreamResult PrintAddressStickers(string reportTemplateName, string reportNo, int cellNo, int reportId)
        {
            List<AddressStickerRowViewModel> addressStickerRowViewModel = new List<AddressStickerRowViewModel>();

            string weburl = url + string.Format("RGReport/GetAddressStickers?reportNo={0}&cellNo={1}&reportID={2}", reportNo, cellNo, reportId);

            try
            {
                HttpResponseMessage responseMessage = client.GetAsync(weburl).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    addressStickerRowViewModel = JsonConvert.DeserializeObject<List<AddressStickerRowViewModel>>(responseData);

                    var generationInfo = GetDocumentGenerationInfo("AddressStickerGenerator", "1.0", addressStickerRowViewModel,
                            reportTemplateName, false);

                    var addressStickerGenerator = new AddressStickerGenerator(generationInfo);

                    byte[] result = addressStickerGenerator.GenerateDocument();
                    string fileName = "AddressStickerReport" + DateTime.Now.ToString("ddMMyyyy_HHmmss") + ".docx";
                    var filePath = WriteOutputToFile(fileName, result);

                    using (var wordDocument = WordprocessingDocument.Open(filePath, true))
                    {
                        wordDocument.ChangeDocumentType(WordprocessingDocumentType.Document);
                        var mainDocumentPart = wordDocument.MainDocumentPart;
                        var document = mainDocumentPart.Document;
                        // Clean up: The user will appreciate a clean document!
                        var helper = new OpenXmlHelper(DocumentGenerationInfo.NamespaceUri);
                        helper.RemoveContentControlsAndKeepContents(document);
                        document.Save();
                    }

                    string contentType = "";

                    //download the file to the user 
                    if (System.IO.File.Exists(filePath))
                    {
                        new FileExtensionContentTypeProvider().TryGetContentType(fileName, out contentType);
                        var stream = System.IO.File.OpenRead(filePath);
                        FileStreamResult oResult = new FileStreamResult(stream, contentType);
                        oResult.FileDownloadName = "AddressStickerReport.docx";
                        return oResult;
                    }
                    else
                    {
                        _logger.Error("RadiographyReportsController->PrintAddressStickers-> Exception : File does not existin the server!");
                        throw new System.InvalidOperationException("Error while downloading the Address Stickers!!");
                    }
                }
                else
                {
                    _logger.Error("RadiographyReportsController->PrintAddressStickers-> Exception : " + responseMessage.ReasonPhrase);
                    throw new System.InvalidOperationException("Error while downloading the Address Stickers!!");
                }
            }
            catch (Exception ex)
            {
                _logger.Error("RadiographyReportsController->PrintAddressStickers-> Exception : " + Logging.GetFullException(ex));
                throw new System.InvalidOperationException("Error while downloading the Address Stickers!!");
            }
        }

        public FileStreamResult GetExcelRGReportDataTable(int rgReportId, bool isFilmSizeInCms)
        {
            RGReportViewModel rgReport = new RGReportViewModel();
            string weburl = url + string.Format("RGReport/GetRGReport?rgReportId={0}", rgReportId);
            List<GridColumn> gridHeaderColumns = new List<GridColumn>();
            string reportNumberToDownload = string.Empty;
            var dynamicExcelRGReport = new List<dynamic>();

            try
            {
                HttpResponseMessage responseMessage = client.GetAsync(weburl).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    rgReport = JsonConvert.DeserializeObject<RGReportViewModel>(responseData);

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

                    reportNumberToDownload = rgReport.ReportNo;

                    var reportTable = new BindableDataGrid.Data.DataTable("Report");
                    var cols = reportTable.Columns;
                    var rows = reportTable.Rows;

                    var headerRow = new BindableDataGrid.Data.DataRow();
                    rows.Add(headerRow);

                    var columnNames = new List<string>()
                    {"SlNo","Location","Thickness","SFD","IQI Designation","IQI Sensitivity","Density", "FilmSize","Observations","Classifactions","Remarks", "ReportNo",
                        "ReportDate", "Film","RTNO","FPNO","HEATNO","DateOfTest","LeadScreenFront","LeadScreenBack","Viewing","Source","SourceSize","Coverage",
                        "ProcedureReference","AcceptanceAsper","TotalNoOfFilms"
                    };

                    foreach (var row in allEnergies)
                    {
                        columnNames.Add(row.Name + " Area");
                    }

                    columnNames.Add("Ir192_Co60 Strength");

                    foreach (var columnName in columnNames)
                    {
                        AddTextColumn(reportTable, columnName, columnName);
                    }

                    foreach (var columnName in columnNames)
                    {
                        headerRow[columnName] = columnName;
                    }

                    var totalFilmCount = rgReport.RGReportRows.Sum(p => p.FilmCount);

                    foreach (RGReportRowViewModel row in rgReport.RGReportRows)
                    {
                        var dataRow = new BindableDataGrid.Data.DataRow();
                        dataRow["SlNo"] = rows.Count;
                        dataRow["Location"] = row.LocationAndSegment ?? string.Empty;
                        dataRow["Thickness"] = row.ThicknessRange;
                        dataRow["SFD"] = row.SFD;
                        dataRow["IQI Designation"] = row.Designation ?? string.Empty;
                        dataRow["IQI Sensitivity"] = row.Sensitivity ?? string.Empty;
                        dataRow["Density"] = row.Density ?? string.Empty;
                        if (!isFilmSizeInCms)
                            dataRow["FilmSize"] = row.FilmCount > 1 ? (row.FilmSizeString + "X" + row.FilmCount ?? string.Empty) : (row.FilmSizeString ?? string.Empty);
                        else
                            dataRow["FilmSize"] = row.FilmCount > 1 ? (row.FilmSizeStringInCms + "X" + row.FilmCount ?? string.Empty) : (row.FilmSizeStringInCms ?? string.Empty);
                        dataRow["Observations"] = row.Findings ?? string.Empty;
                        dataRow["Classifactions"] = row.Classifications ?? string.Empty;
                        dataRow["Remarks"] = row.RemarkText ?? string.Empty;
                        dataRow["ReportNo"] = rgReport.ReportNo ?? string.Empty;
                        dataRow["ReportDate"] = rgReport.ReportDate.ToString("dd/MM/yyyy");
                        dataRow["Film"] = rgReport.Film ?? string.Empty;
                        dataRow["RTNO"] = rgReport.RTNo ?? string.Empty;
                        dataRow["FPNO"] = rgReport.FixedPattern != null ? rgReport.FixedPattern.FPNo : string.Empty;
                        dataRow["HEATNO"] = rgReport.HeatNo ?? string.Empty;
                        dataRow["DateOfTest"] = rgReport.DateOfTest.ToString("dd/MM/yyyy");
                        dataRow["LeadScreenFront"] = rgReport.LeadScreen;
                        dataRow["LeadScreenBack"] = rgReport.LeadScreenBack;
                        #region # Sankaran sir told to change this on 26/04/2022
                        //dataRow["Viewing"] = rgReport.Viewing ?? string.Empty;
                        //dataRow["Source"] = rgReport.Source ?? string.Empty;
                        //dataRow["SourceSize"] = rgReport.SourceSize ?? string.Empty;
                        dataRow["Viewing"] = row.FilmCount > 1 ? "Double" : "Single";
                        dataRow["Source"] = row.EnergyID == 1 ? "Co 60" : "Ir 192";
                        dataRow["SourceSize"] = row.EnergyID == 1 ? "3.2 mm x 3.5 mm" : "2.7 mm x 1.2 mm";
                        #endregion
                        
                        dataRow["Coverage"] = rgReport.Coverage != null ? rgReport.Coverage.CoverageName : string.Empty;
                        dataRow["ProcedureReference"] = rgReport.ProcedureRef ?? string.Empty;
                        dataRow["AcceptanceAsper"] = rgReport.AcceptanceAsPer ?? string.Empty;
                        dataRow["TotalNoOfFilms"] = row.FilmCount;    //totalFilmCount;
                        dataRow["Ir192_Co60 Strength"] = rgReport.Strength ?? string.Empty;

                        foreach (var en in allEnergies)
                        {
                            if (!isFilmSizeInCms)
                            {
                                dataRow[en.Name + " Area"] = rgReport.RGReportRows
                                    .Where(p => p.EnergyID == en.ID &&
                                                //  p.RemarkText != "RETAKE" &&
                                                p.SlNo == rows.Count)
                                    .Sum(p => p.FilmSize.Area * p.FilmCount);
                            }
                            else
                            {
                                dataRow[en.Name + " Area"] = rgReport.RGReportRows
                                   .Where(p => p.EnergyID == en.ID &&
                                               //  p.RemarkText != "RETAKE" &&
                                               p.SlNo == rows.Count)
                                   .Sum(p => p.FilmSize.AreaInCms * p.FilmCount);
                            }
                        }

                        rows.Add(dataRow);
                    }

                    string fileName = "Report No " + reportNumberToDownload + DateTime.Now.ToString("ddMMyyyy_HHmmss") + ".xml";
                    var filePath = WriteXMLToFile(fileName);

                    var ds = new BindableDataGrid.Data.DataSet("ReportDataSet");
                    ds.Tables.Add(reportTable);

                    Thread t = new Thread(() =>
                    {
                        BindableDataGrid.BindableDataGrid reportGrid = new BindableDataGrid.BindableDataGrid();
                        reportGrid.DataSource = ds;
                        reportGrid.DataMember = "Report";
                        reportGrid.HeadersVisibility = System.Windows.Controls.DataGridHeadersVisibility.None;
                        reportGrid.DataBind();
                        reportGrid.Export("Praveen", "Gama", "", 1, filePath);
                    });

                    t.SetApartmentState(ApartmentState.STA);
                    t.Start();

                    //Wait for Thread to complete here
                    while (t.IsAlive)
                    {

                    }

                    string contentType = "";

                    //download the file to the user 
                    if (System.IO.File.Exists(filePath))
                    {
                        new FileExtensionContentTypeProvider().TryGetContentType(fileName, out contentType);
                        var stream = System.IO.File.OpenRead(filePath);
                        FileStreamResult oResult = new FileStreamResult(stream, contentType);
                        oResult.FileDownloadName = "Report No " + reportNumberToDownload + ".xml";
                        return oResult;
                    }
                    else
                        throw new System.InvalidOperationException("Error while getting the Excel Report!!");
                }
                else
                {
                    _logger.Error("RadiographyReportsController->GetExcelRGReportDataTable-> Exception : " + responseMessage.ReasonPhrase);
                    throw new System.InvalidOperationException("Error while getting the Excel Report!!");
                }
            }
            catch (Exception ex)
            {
                _logger.Error("RadiographyReportsController->GetExcelRGReportDataTable-> Exception : " + Logging.GetFullException(ex));
                throw new System.InvalidOperationException("Error while getting the Excel Report!!");
            }

            throw new System.InvalidOperationException("Error while getting the Excel Report!!");
        }

        private static void AddTextColumn(BindableDataGrid.Data.DataTable reportTable, String columnName, String caption)
        {
            BindableDataGrid.Data.DataColumn dc = new BindableDataGrid.Data.DataColumn(columnName);
            dc.Caption = caption;
            dc.ReadOnly = true;
            dc.DataType = typeof(String);
            dc.AllowResize = true;
            dc.AllowSort = false;
            dc.AllowReorder = false;
            reportTable.Columns.Add(dc);
        }

        /// <summary>
        /// Writes the output to file.
        /// </summary>
        /// <param name="fileName">Name of the file.</param>
        /// <param name="fileContents">The file contents.</param>
        private string WriteXMLToFile(string fileName)
        {
            string fileLocation = config.GetSection("GeneratedReportsPath").Value;
            string FullPath = System.IO.Path.Combine(fileLocation, fileName);
            return FullPath;
        }
    }
}
