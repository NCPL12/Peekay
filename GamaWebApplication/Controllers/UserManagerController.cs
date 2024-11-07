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
    public class UserManagerController : Controller
    {
        HttpClient client;
        string url = string.Empty;
        private readonly IConfiguration config;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(UserManagerController));

        public UserManagerController(IConfiguration configuration)
        {
            config = configuration;
            url = config.GetSection("WebAPIUrl").Value;

            client = new HttpClient();
            client.BaseAddress = new Uri(url);
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        public JsonResult GetAllUsers()
        {
            List<UserViewModel> allUsers = new List<UserViewModel>();
            string weburl = url + "UserManager/GetAllUsers";
            try
            {
                HttpResponseMessage responseMessage = client.GetAsync(weburl).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    allUsers = JsonConvert.DeserializeObject<List<UserViewModel>>(responseData);
                }
                else
                {
                    _logger.Error("UserController->GetAllUsers-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = Gama_Utilities.Resources.User.ErrorWhileLoadingUser });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("UserController->GetAllUsers-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = Gama_Utilities.Resources.User.ErrorWhileLoadingUser });
            }
            return Json(new { isSuccess = true, allUsers = allUsers, message = Gama_Utilities.Resources.User.UserDetailsLoadedSuccessfully });
        }

        [HttpPost]
        public async Task<JsonResult> UpdateUser([FromBody] UserViewModel userViewModel)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "UserManager";

                responseMessage = await client.PutAsJsonAsync(weburl, userViewModel);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = Gama_Utilities.Resources.User.UserDetailsUpdatedSuccessfully });
                else
                {
                    _logger.Error("UserController->UpdateUser-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = Gama_Utilities.Resources.User.ErrorWhileUpdatingUserDetails });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("UserController->UpdateUser-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = Gama_Utilities.Resources.User.ErrorWhileUpdatingUserDetails });
            }
        }

        [HttpPost]
        public async Task<JsonResult> AddUser([FromBody] UserViewModel userViewModel)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "UserManager";

                responseMessage = await client.PostAsJsonAsync(weburl, userViewModel);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = Gama_Utilities.Resources.User.UserDetailsAddedSuccessfully });
                else
                {
                    _logger.Error("UserController->AddUser-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = Gama_Utilities.Resources.User.ErrorWhileAddingUserDetails });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("UserController->AddUser-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = Gama_Utilities.Resources.User.ErrorWhileAddingUserDetails });
            }
        }

        [HttpDelete]
        public async Task<JsonResult> DeleteUser(Guid userId)
        {
            try
            {
                HttpResponseMessage responseMessage;
                string weburl = url + "UserManager?userId=" + userId;

                responseMessage = await client.DeleteAsync(weburl);

                if (responseMessage.IsSuccessStatusCode)
                    return Json(new { isSuccess = true, message = Gama_Utilities.Resources.User.UserDeletedSuccessfully });
                else
                {
                    _logger.Error("UserController->DeleteUser-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = Gama_Utilities.Resources.User.ErrorWhileDeletingUser });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("UserController->DeleteUser-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = Gama_Utilities.Resources.User.ErrorWhileDeletingUser });
            }
        }

        public JsonResult GetAllRoles()
        {
            List<RoleViewModel> allRoles = new List<RoleViewModel>();
            string weburl = url + "UserManager/GetAllRoles";
            try
            {
                HttpResponseMessage responseMessage = client.GetAsync(weburl).Result;
                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    allRoles = JsonConvert.DeserializeObject<List<RoleViewModel>>(responseData);
                }
                else
                {
                    _logger.Error("UserController->GetAllUsers-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = Gama_Utilities.Resources.User.ErrorWhileLoadingRoles });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("UserController->GetAllRoles-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = Gama_Utilities.Resources.User.ErrorWhileLoadingRoles });
            }
            return Json(new { isSuccess = true, allRoles = allRoles, message = Gama_Utilities.Resources.User.RolesLoadedSuccessfully });
        }
    }
}
