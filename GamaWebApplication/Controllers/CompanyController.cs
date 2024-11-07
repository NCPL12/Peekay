using Gama_Model.ViewModel;
using Gama_Utilities.Resources;
using Gama_Utilities.Utility;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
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
    public class CompanyController : Controller
    {
        HttpClient client;
        string url = string.Empty;
        private readonly IConfiguration config;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(CompanyController));

        public CompanyController(IConfiguration configuration)
        {
            config = configuration;
            url = config.GetSection("WebAPIUrl").Value;

            client = new HttpClient();
            client.BaseAddress = new Uri(url);
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        public JsonResult GetRegisteredCompany()
        {
            CompanyViewModel companyViewModel = new CompanyViewModel();
            string weburl = url + "Company/GetRegisteredCompany";
            try
            {
                HttpResponseMessage responseMessage = client.GetAsync(weburl).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    companyViewModel = JsonConvert.DeserializeObject<CompanyViewModel>(responseData);
                }
                else
                {
                    _logger.Error("CompanyController->GetRegisteredCompany-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, companyViewModel = companyViewModel, message = Company.ErrorWhileLoadingRegisteredCompany });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("CompanyController->GetRegisteredCompany-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, companyViewModel = companyViewModel, message = Company.ErrorWhileLoadingRegisteredCompany });
            }

            return Json(new { isSuccess = true, companyViewModel = companyViewModel, message = Company.CompanyDetailsLoadedSuccessfully });
        }

        [HttpPost]
        public async Task<JsonResult> UpdateCompany([FromBody] CompanyViewModel companyViewModel)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "Company/" + companyViewModel.ID;

                responseMessage = await client.PutAsJsonAsync(weburl, companyViewModel);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = Company.CompanyDetailsUpdatedSuccessfully });
                else
                {
                    _logger.Error("CompanyController->UpdateCompany-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = Company.ErrorWhileUpdatingCompanyDetails });
                }
            }
            catch (Exception ex)
            {

                _logger.Error("CompanyController->UpdateCompany-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = Company.ErrorWhileUpdatingCompanyDetails });
            }
        }

        [HttpPost]
        public async Task<JsonResult> SubmitLogo(IList<IFormFile> postedFiles)
        {
            byte[] fileBuffer = null;

            foreach (var postedFile in postedFiles)
            {
                string fileName = Path.GetFileName(postedFile.FileName);
                using (var ms = new MemoryStream())
                {
                    postedFile.CopyTo(ms);
                    fileBuffer = ms.ToArray();
                }

                UploadedFileViewModel File = new UploadedFileViewModel()
                {
                    FileName = fileName,
                    FileType = "image",
                    FileExtension = System.IO.Path.GetExtension(fileName),
                    FileData = fileBuffer
                };

                try
                {
                    HttpResponseMessage responseMessage;
                    string weburl = url + "UploadedFile";

                    responseMessage = await client.PostAsJsonAsync(weburl, File);

                    if (responseMessage.IsSuccessStatusCode)
                    {
                        var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                        int logoId = JsonConvert.DeserializeObject<int>(responseData);
                        return Json(new { isSuccess = true, logoId = logoId, message = Company.LogoAddedSuccessfully });
                    }
                    else
                    {
                        _logger.Error("CompanyController->SubmitLogo-> Exception : " + responseMessage.ReasonPhrase);
                        return Json(new { isSuccess = false, message = Company.ErrorWhileAddingLogo });
                    }
                }
                catch (Exception ex)
                {
                    _logger.Error("CompanyController->SubmitLogo-> Exception : " + Logging.GetFullException(ex));
                    return Json(new { isSuccess = false, message = Company.ErrorWhileAddingLogo });
                }
            }

            return Json(new { isSuccess = true, message = Company.LogoAddedSuccessfully });
        }

        [HttpPost]
        public async Task<JsonResult> DeleteLogo(IList<IFormFile> postedFiles)
        {
            try
            {
                int logoId = 0;
                HttpResponseMessage responseMessage;
                foreach (var postedFile in postedFiles)
                {
                    string weburl = url + "UploadedFile?fileId=" + Convert.ToInt32(postedFile.FileName);

                    responseMessage = await client.DeleteAsync(weburl);

                    if (responseMessage.IsSuccessStatusCode)
                        return Json(new { isSuccess = true, message = Company.LogoDeletedSuccessfully });
                    else
                    {
                        _logger.Error("CompanyController->DeleteLogo-> Exception : " + responseMessage.ReasonPhrase);
                        return Json(new { isSuccess = false, message = Company.ErrorWhileDeletingLogo });
                    }
                }

                return Json(new { isSuccess = true, message = Company.LogoDeletedSuccessfully });
            }
            catch (Exception ex)
            {
                _logger.Error("CompanyController->DeleteLogo-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = Company.ErrorWhileDeletingLogo });
            }
        }
    }
}
