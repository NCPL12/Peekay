using Gama_Model.ViewModel;
using Gama_Utilities.Resources;
using Gama_Utilities.Utility;
using GamaWebApplication.Helpers;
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
    public class CustomerController : Controller
    {
        HttpClient client;
        string url = string.Empty;
        private readonly IConfiguration config;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(CustomerController));

        public CustomerController(IConfiguration configuration)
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

        public JsonResult GetAllCustomers()
        {
            List<CustomerViewModel> allCustomers = new List<CustomerViewModel>();
            UserViewModel userViewModel = Utilities.GetUserDetailsFromUserClaims(HttpContext);
            string weburl = url + "Customer/GetAllCustomers?userId=" + userViewModel.UserId;
            try
            {
                HttpResponseMessage responseMessage = client.GetAsync(weburl).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    allCustomers = JsonConvert.DeserializeObject<List<CustomerViewModel>>(responseData);
                }
                else
                {
                    _logger.Error("CustomerController->GetAllCustomers-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, companyViewModel = allCustomers, message = Customer.CustomerDetailsLoadedSuccessfully });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("CustomerController->GetAllCustomers-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, allCustomers = allCustomers, message = Customer.ErrorWhileLoadingCustomer });
            }

            return Json(new { isSuccess = true, allCustomers = allCustomers, message = Customer.CustomerDetailsLoadedSuccessfully });
        }

        [HttpPost]
        public async Task<JsonResult> UpdateCustomer([FromBody] CustomerViewModel customerViewModel)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "Customer";

                responseMessage = await client.PutAsJsonAsync(weburl, customerViewModel);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = Customer.CustomerDetailsUpdatedSuccessfully });
                else
                {
                    _logger.Error("CustomerController->UpdateCustomer-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = Customer.ErrorWhileUpdatingCustomerDetails });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("CustomerController->UpdateCustomer-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = Customer.ErrorWhileUpdatingCustomerDetails });
            }
        }

        [HttpPost]
        public async Task<JsonResult> AddCustomer([FromBody] CustomerViewModel customerViewModel)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "Customer";

                responseMessage = await client.PostAsJsonAsync(weburl, customerViewModel);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = Customer.CustomerDetailsAddedSuccessfully });
                else
                {
                    _logger.Error("CustomerController->AddCustomer-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = Customer.ErrorWhileAddingCustomerDetails });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("CustomerController->AddCustomer-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = Customer.ErrorWhileAddingCustomerDetails });
            }
        }

        [HttpDelete]
        public async Task<JsonResult> DeleteCustomer(int customerId)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "Customer?customerId=" + customerId;

                responseMessage = await client.DeleteAsync(weburl);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = Customer.CustomerDeletedSuccessfully });
                else
                {
                    _logger.Error("CustomerController->DeleteCustomer-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = Customer.ErrorWhileDeletingCustomer });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("CustomerController->DeleteCustomer-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = Customer.ErrorWhileDeletingCustomer });
            }
        }

        public JsonResult GetAllCustomersByFoundry(int foundryId)
        {
            List<CustomerViewModel> allCustomers = new List<CustomerViewModel>();
            string weburl = url + "Customer/GetAllCustomersByFoundry?foundryId=" + foundryId;
            try
            {
                HttpResponseMessage responseMessage = client.GetAsync(weburl).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    allCustomers = JsonConvert.DeserializeObject<List<CustomerViewModel>>(responseData);
                }
                else
                {
                    _logger.Error("CustomerController->GetAllCustomersByFoundry-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, companyViewModel = allCustomers, message = Customer.CustomerDetailsLoadedSuccessfully });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("CustomerController->GetAllCustomersByFoundry-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, allCustomers = allCustomers, message = Customer.ErrorWhileLoadingCustomer });
            }

            return Json(new { isSuccess = true, allCustomers = allCustomers, message = Customer.CustomerDetailsLoadedSuccessfully });
        }
    }
}
