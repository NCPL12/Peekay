using Gama_Model.ViewModel;
using Gama_Utilities.Resources;
using Gama_Utilities.Utility;
using GamaWebApplication.Helpers;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Threading.Tasks;
using GamaWebApplication.Filters;

namespace GamaWebApplication.Controllers
{
    public class AccountController : Controller
    {
        HttpClient client;
        string url = string.Empty;
        private readonly IConfiguration config;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(CastingHandledReportController));

        public AccountController(IConfiguration configuration)
        {
            config = configuration;
            url = config.GetSection("WebAPIUrl").Value;

            client = new HttpClient();
            client.Timeout = TimeSpan.FromMinutes(10);
            client.BaseAddress = new Uri(url);
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        [HttpPost]
        public async Task<JsonResult> Login([FromBody] UserViewModel userViewModel)
        {
            try
            {
                _logger.Info("AccountController --> Login --> Start : " + DateTime.Now);

                HttpResponseMessage responseMessage;
                string weburl = url + "UserManager/AuthenticateUser";

                _logger.Info("AccountController --> Login --> weburl : " + weburl);

                responseMessage = await client.PostAsJsonAsync(weburl, userViewModel);

                if (responseMessage.IsSuccessStatusCode)
                {
                    _logger.Info("AccountController --> Login --> API success : " + DateTime.Now);

                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    userViewModel = JsonConvert.DeserializeObject<UserViewModel>(responseData);

                    if (userViewModel.IsUserAuthenticated)
                    {
                        ClaimsIdentity identity = null;
                        //Create the identity for the user  
                        identity = new ClaimsIdentity(new[]
                        {
                                new Claim(ClaimTypes.Name, userViewModel.UserName),
                                new Claim(ClaimTypes.Sid, Convert.ToString(userViewModel.UserId)),
                                new Claim(ClaimTypes.GivenName, userViewModel.FriendlyName),
                                new Claim(ClaimTypes.Role, userViewModel.RoleName),
                                new Claim(ClaimTypes.NameIdentifier,Convert.ToString(userViewModel.FoundryId)),
                                new Claim(ClaimTypes.Country,Convert.ToString(userViewModel.CustomerId)),
                                new Claim(ClaimTypes.HomePhone,Convert.ToString(userViewModel.FoundryName)),
                                new Claim(ClaimTypes.MobilePhone,Convert.ToString(userViewModel.CustomerName))
                        }, CookieAuthenticationDefaults.AuthenticationScheme);

                        var principal = new ClaimsPrincipal(identity);

                        var login = HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
                        HttpContext.Session.SetString("ID", Convert.ToString(userViewModel.UserId));

                        _logger.Info("AccountController --> Login --> Pricipal login complete : " + DateTime.Now);

                        return Json(new { isSuccess = true, userViewModel = userViewModel, message = Gama_Utilities.Resources.User.UserDetailsLoadedSuccessfully });
                    }
                    else
                    {
                        return Json(new { isSuccess = false, message = Gama_Utilities.Resources.User.InvalidUsernamePassword });
                    }
                }
                else
                {
                    _logger.Error("AccountController->Login-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = Gama_Utilities.Resources.User.ErrorWhileTryingToLogin });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("AccountController->Login-> Exception : " + Logging.GetFullException(ex));
                return Json(new
                {
                    isSuccess = false,
                    message = Gama_Utilities.Resources.User.ErrorWhileTryingToLogin
                });
            }
        }

        [Authorize]
        public JsonResult LogOut()
        {
            try
            {
                HttpContext.SignOutAsync();

                return new JsonResult(new { success = true });
            }
            catch (Exception)
            {
                return new JsonResult(new { success = false, message = "Error logging out!" });
            }

        }

        [SessionTimeout]
        [HttpPost]
        [Authorize]
        public async Task<JsonResult> ChangePassword([FromBody] UserViewModel userViewModel)
        {
            try
            {
                UserViewModel userProfileViewModel = Utilities.GetUserDetailsFromUserClaims(HttpContext);
                userViewModel.UserName = userProfileViewModel.UserName;

                HttpResponseMessage responseMessage;
                string weburl = url + "UserManager/ChangePassword";

                responseMessage = await client.PostAsJsonAsync(weburl, userViewModel);

                if (responseMessage.IsSuccessStatusCode)
                {
                    var responseData = responseMessage.Content.ReadAsStringAsync().Result;
                    bool passwordChanged = JsonConvert.DeserializeObject<bool>(responseData);
                    if (passwordChanged)
                        return Json(new { isSuccess = true, message = Gama_Utilities.Resources.User.PasswordChangedSuccessfully });
                    else
                        return Json(new { isSuccess = false, message = Gama_Utilities.Resources.User.OldPasswordDoesNotMatch });
                }
                else
                {
                    _logger.Error("UserController->ChangePassword-> Exception : " + responseMessage.ReasonPhrase);
                    return Json(new { isSuccess = false, message = Gama_Utilities.Resources.User.ErroWhileChangingPassword });
                }
            }
            catch (Exception ex)
            {
                _logger.Error("UserController->ChangePassword-> Exception : " + Logging.GetFullException(ex));
                return Json(new { isSuccess = false, message = Gama_Utilities.Resources.User.ErroWhileChangingPassword });
            }
        }

        [HttpGet]
        public JsonResult GetUserDetails()
        {
            var identity = HttpContext.User;
            if (HttpContext.Session == null ||
                             !HttpContext.Session.TryGetValue("ID", out byte[] val))
            {
                HttpContext.SignOutAsync();
                return new JsonResult(new { success = false });
            }

            if (identity != null && identity.Identity.IsAuthenticated)
            {
                UserViewModel userViewModel = Utilities.GetUserDetailsFromUserClaims(HttpContext);
                return new JsonResult(new { userViewModel = userViewModel, success = true });
            }
            else
            {
                return new JsonResult(new { success = false });
            }
        }
    }
}
