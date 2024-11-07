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
using System.Net.Http.Json;
using System.Threading.Tasks;
using GamaWebApplication.Filters;

namespace GamaWebApplication.Controllers
{
    [SessionTimeout]
    public class MasterDataController : Controller
    {
        HttpClient client;
        string url = string.Empty;
        private readonly IConfiguration config;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(MasterDataController));

        public MasterDataController(IConfiguration configuration)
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

        #region Acceptance As Per
        public JsonResult GetAllAcceptanceAsPer()
        {
            List<AcceptanceAsPerViewModel> allAcceptanceAsPer = new List<AcceptanceAsPerViewModel>();
            string weburl = url + "AcceptanceAsPer/GetAllAcceptanceAsPer";
            try
            {
                HttpResponseMessage responseMessage = client.GetAsync(weburl).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    allAcceptanceAsPer = JsonConvert.DeserializeObject<List<AcceptanceAsPerViewModel>>(responseData);
                }
                else
                {
                    _logger.Error("MasterDataController->GetAllAcceptanceAsPer-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = MasterData.ErrorWhileLoadingAcceptanceAsPer });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("MasterDataController->GetAllAcceptanceAsPer-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = MasterData.ErrorWhileLoadingAcceptanceAsPer });
            }

            return Json(new { isSuccess = true, allAcceptanceAsPer = allAcceptanceAsPer, message = MasterData.AcceptanceAsPerDetailsLoadedSuccessfully });
        }

        [HttpPost]
        public async Task<JsonResult> UpdateAcceptanceAsPer([FromBody] AcceptanceAsPerViewModel acceptanceAsPerViewModel)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "AcceptanceAsPer";

                responseMessage = await client.PutAsJsonAsync(weburl, acceptanceAsPerViewModel);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = MasterData.AcceptanceAsPerDetailsLoadedSuccessfully });
                else
                {
                    _logger.Error("MasterDataController->UpdateAcceptanceAsPer-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = MasterData.ErrorWhileUpdatingAcceptanceAsPerDetails });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("MasterDataController->UpdateAcceptanceAsPer-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = MasterData.ErrorWhileUpdatingAcceptanceAsPerDetails });
            }
        }

        [HttpPost]
        public async Task<JsonResult> AddAcceptanceAsPer([FromBody] AcceptanceAsPerViewModel acceptanceAsPerViewModel)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "AcceptanceAsPer";

                responseMessage = await client.PostAsJsonAsync(weburl, acceptanceAsPerViewModel);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = MasterData.AcceptanceAsPerDetailsAddedSuccessfully });
                else
                {
                    _logger.Error("MasterDataController->AddAcceptanceAsPer-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = MasterData.ErrorWhileAddingAcceptanceAsPerDetails });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("MasterDataController->AddAcceptanceAsPer-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = MasterData.ErrorWhileAddingAcceptanceAsPerDetails });
            }
        }

        [HttpDelete]
        public async Task<JsonResult> DeleteAcceptanceAsPer(int acceptanceAsPerId)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "AcceptanceAsPer?acceptanceAsPerId=" + acceptanceAsPerId;

                responseMessage = await client.DeleteAsync(weburl);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = MasterData.AcceptanceAsPerDeletedSuccessfully });
                else
                {
                    _logger.Error("MasterDataController->DeleteAcceptanceAsPer-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = MasterData.ErrorWhileDeletingAcceptanceAsPer });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("MasterDataController->DeleteAcceptanceAsPer-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = MasterData.ErrorWhileDeletingAcceptanceAsPer });
            }
        }
        #endregion

        #region Obsevation
        public JsonResult GetAllObservations()
        {
            List<ObservationViewModel> allObservations = new List<ObservationViewModel>();
            string weburl = url + "Observation/GetAllObservations";
            try
            {
                HttpResponseMessage responseMessage = client.GetAsync(weburl).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    allObservations = JsonConvert.DeserializeObject<List<ObservationViewModel>>(responseData);
                }
                else
                {
                    _logger.Error("MasterDataController->GetAllObservations-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = MasterData.ErrorWhileLoadingObservation });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("MasterDataController->GetAllObservations-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = MasterData.ErrorWhileLoadingObservation });
            }

            return Json(new { isSuccess = true, allObservations = allObservations, message = MasterData.ObservationDetailsLoadedSuccessfully });
        }

        [HttpPost]
        public async Task<JsonResult> UpdateObservation([FromBody] ObservationViewModel observationViewModel)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "Observation";

                responseMessage = await client.PutAsJsonAsync(weburl, observationViewModel);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = MasterData.ObservationDetailsUpdatedSuccessfully });
                else
                {
                    _logger.Error("MasterDataController->UpdateObservation-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = MasterData.ErrorWhileUpdatingObservationDetails });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("MasterDataController->UpdateObservation-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = MasterData.ErrorWhileUpdatingObservationDetails });
            }
        }

        [HttpPost]
        public async Task<JsonResult> AddObservation([FromBody] ObservationViewModel observationViewModel)
        {
            HttpResponseMessage responseMessage;
            try
            {
                string weburl = url + "Observation";

                responseMessage = await client.PostAsJsonAsync(weburl, observationViewModel);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = MasterData.ObservationDetailsAddedSuccessfully });
                else
                {
                    _logger.Error("MasterDataController->AddObservation-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = MasterData.ErrorWhileAddingObservationDetails });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("MasterDataController->AddObservation-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = MasterData.ErrorWhileAddingObservationDetails });
            }
        }

        [HttpDelete]
        public async Task<JsonResult> DeleteObservation(int observationId)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "Observation?observationId=" + observationId;

                responseMessage = await client.DeleteAsync(weburl);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = MasterData.ObservationDeletedSuccessfully });
                else
                {
                    _logger.Error("MasterDataController->DeleteObservation-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = MasterData.ErrorWhileDeletingObservation });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("MasterDataController->DeleteObservation-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = MasterData.ErrorWhileDeletingObservation });
            }
        }
        #endregion

        #region Procedure Reference
        public JsonResult GetAllProcedureReferences()
        {
            List<ProcedureReferenceViewModel> allProcedureReferences = new List<ProcedureReferenceViewModel>();
            string weburl = url + "ProcedureReference/GetAllProcedureReferences";
            try
            {
                HttpResponseMessage responseMessage = client.GetAsync(weburl).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    allProcedureReferences = JsonConvert.DeserializeObject<List<ProcedureReferenceViewModel>>(responseData);
                }
                else
                {
                    _logger.Error("MasterDataController->GetAllProcedureReferences-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = MasterData.ErrorWhileLoadingProcedureReference });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("MasterDataController->GetAllProcedureReferences-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = MasterData.ErrorWhileLoadingProcedureReference });
            }

            return Json(new { isSuccess = true, allProcedureReferences = allProcedureReferences, message = MasterData.ProcedureReferenceDetailsLoadedSuccessfully });
        }

        [HttpPost]
        public async Task<JsonResult> UpdateProcedureReference([FromBody] ProcedureReferenceViewModel procedureReferenceViewModel)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "ProcedureReference";

                responseMessage = await client.PutAsJsonAsync(weburl, procedureReferenceViewModel);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = MasterData.AcceptanceAsPerDetailsUpdatedSuccessfully });
                else
                {
                    _logger.Error("MasterDataController->UpdateProcedureReference-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = MasterData.ErrorWhileUpdatingProcedureReferenceDetails });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("MasterDataController->UpdateProcedureReference-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = MasterData.ErrorWhileUpdatingProcedureReferenceDetails });
            }
        }

        [HttpPost]
        public async Task<JsonResult> AddProcedureReference([FromBody] ProcedureReferenceViewModel procedureReferenceViewModel)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "ProcedureReference";

                responseMessage = await client.PostAsJsonAsync(weburl, procedureReferenceViewModel);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = MasterData.ProcedureReferenceDetailsAddedSuccessfully });
                else
                {
                    _logger.Error("MasterDataController->AddProcedureReference-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = MasterData.ErrorWhileAddingProcedureReferenceDetails });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("MasterDataController->AddProcedureReference-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = MasterData.ErrorWhileAddingProcedureReferenceDetails });
            }
        }

        [HttpDelete]
        public async Task<JsonResult> DeleteProcedureReference(int procedureReferenceId)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "ProcedureReference?procedureReferenceId=" + procedureReferenceId;

                responseMessage = await client.DeleteAsync(weburl);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = MasterData.ProcedureReferenceDeletedSuccessfully });
                else
                {
                    _logger.Error("MasterDataController->DeleteProcedureReference-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = MasterData.ErrorWhileDeletingProcedureReference });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("MasterDataController->DeleteProcedureReference-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = MasterData.ErrorWhileDeletingProcedureReference });
            }
        }
        #endregion

        #region Specification
        public JsonResult GetAllSpecifications()
        {
            List<SpecificationViewModel> allSpecifications = new List<SpecificationViewModel>();
            string weburl = url + "Specification/GetAllSpecifications";
            try
            {
                HttpResponseMessage responseMessage = client.GetAsync(weburl).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    allSpecifications = JsonConvert.DeserializeObject<List<SpecificationViewModel>>(responseData);
                }
                else
                {
                    _logger.Error("MasterDataController->GetAllSpecifications-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = MasterData.ErrorWhileLoadingSpecification });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("MasterDataController->GetAllSpecifications-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = MasterData.ErrorWhileLoadingSpecification });
            }

            return Json(new { isSuccess = true, allSpecifications = allSpecifications, message = MasterData.SpecificationDetailsLoadedSuccessfully });
        }

        [HttpPost]
        public async Task<JsonResult> UpdateSpecification([FromBody] SpecificationViewModel specificationViewModel)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "Specification";

                responseMessage = await client.PutAsJsonAsync(weburl, specificationViewModel);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = MasterData.SpecificationDetailsUpdatedSuccessfully });
                else
                {
                    _logger.Error("MasterDataController->UpdateSpecification-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = MasterData.ErrorWhileUpdatingSpecificationDetails });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("MasterDataController->UpdateSpecification-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = MasterData.ErrorWhileUpdatingSpecificationDetails });
            }
        }

        [HttpPost]
        public async Task<JsonResult> AddSpecification([FromBody] SpecificationViewModel specificationViewModel)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "Specification";

                responseMessage = await client.PostAsJsonAsync(weburl, specificationViewModel);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = MasterData.SpecificationDetailsAddedSuccessfully });
                else
                {
                    _logger.Error("MasterDataController->AddSpecification-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = MasterData.ErrorWhileAddingSpecificationDetails });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("MasterDataController->AddSpecification-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = MasterData.ErrorWhileAddingSpecificationDetails });
            }
        }

        [HttpDelete]
        public async Task<JsonResult> DeleteSpecification(int specificationId)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "Specification?specificationId=" + specificationId;

                responseMessage = await client.DeleteAsync(weburl);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = MasterData.SpecificationDeletedSuccessfully });
                else
                {
                    _logger.Error("MasterDataController->DeleteSpecification-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = MasterData.ErrorWhileDeletingRetakeReason });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("MasterDataController->DeleteSpecification-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = MasterData.ErrorWhileDeletingRetakeReason });
            }
        }
        #endregion

        #region Retake Reason
        public JsonResult GetAllRetakeReasons()
        {
            List<RetakeReasonViewModel> allRetakeReasons = new List<RetakeReasonViewModel>();
            string weburl = url + "RetakeReason/GetAllRetakeReasons";
            try
            {
                HttpResponseMessage responseMessage = client.GetAsync(weburl).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    allRetakeReasons = JsonConvert.DeserializeObject<List<RetakeReasonViewModel>>(responseData);
                }
                else
                {
                    _logger.Error("MasterDataController->GetAllRetakeReasons-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = MasterData.RetakeReasonDetailsLoadedSuccessfully });
                }
            }
            catch (System.Net.Sockets.SocketException ex)
            {
                _logger.Error("MasterDataController->GetAllRetakeReasons-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = MasterData.ErrorWhileLoadingRetakeReason });
            }
            return Json(new { isSuccess = true, allRetakeReasons = allRetakeReasons, message = MasterData.RetakeReasonDetailsLoadedSuccessfully });
        }

        [HttpPost]
        public async Task<JsonResult> UpdateRetakeReason([FromBody] RetakeReasonViewModel retakeReasonViewModel)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "RetakeReason";

                responseMessage = await client.PutAsJsonAsync(weburl, retakeReasonViewModel);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = MasterData.RetakeReasonDetailsUpdatedSuccessfully });
                else
                {
                    _logger.Error("MasterDataController->UpdateRetakeReason-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = MasterData.ErrorWhileUpdatingRetakeReasonDetails });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("MasterDataController->UpdateRetakeReason-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = MasterData.ErrorWhileUpdatingRetakeReasonDetails });
            }
        }

        [HttpPost]
        public async Task<JsonResult> AddRetakeReason([FromBody] RetakeReasonViewModel retakeReasonViewModel)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "RetakeReason";

                responseMessage = await client.PostAsJsonAsync(weburl, retakeReasonViewModel);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = MasterData.RetakeReasonDetailsAddedSuccessfully });
                else
                {
                    _logger.Error("MasterDataController->AddRetakeReason-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = MasterData.ErrorWhileAddingRetakeReasonDetails });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("MasterDataController->AddRetakeReason-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = MasterData.ErrorWhileAddingRetakeReasonDetails });
            }
        }

        [HttpDelete]
        public async Task<JsonResult> DeleteRetakeReason(int retakeReasonId)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "RetakeReason?retakeReasonId=" + retakeReasonId;

                responseMessage = await client.DeleteAsync(weburl);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = MasterData.RetakeReasonDeletedSuccessfully });
                else
                {
                    _logger.Error("MasterDataController->DeleteRetakeReason-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = MasterData.ErrorWhileDeletingRetakeReason });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("MasterDataController->DeleteRetakeReason-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = MasterData.ErrorWhileDeletingRetakeReason });
            }
        } 
        #endregion
    }
}
