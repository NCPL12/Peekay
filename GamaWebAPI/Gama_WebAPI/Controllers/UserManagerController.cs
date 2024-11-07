using Gama_Model.ViewModel;
using Gama_Utilities.Utility;
using Gama_WebAPI.Repository.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class UserManagerController : ControllerBase
    {
        IUserManagerRepository _userManagerRepository;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(UserManagerController));

        public UserManagerController(IUserManagerRepository userManagerRepository)
        {
            _userManagerRepository = userManagerRepository;
        }

        [HttpGet]
        [Route("GetAllUsers")]
        public IActionResult GetAllUsers()
        {
            try
            {
                return Ok(_userManagerRepository.GetAllUsers());
            }
            catch (Exception ex)
            {
                _logger.Error("UserController->GetAllUsers-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpPut]
        public IActionResult UpdateUser(UserViewModel userViewModel)
        {
            try
            {
                _userManagerRepository.UpdateUser(userViewModel);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("UserController->UpdateUser-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpPost]
        public IActionResult AddUser(UserViewModel userViewModel)
        {
            try
            {
                _userManagerRepository.AddUser(userViewModel);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("UserController->AddUser-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpDelete]
        public IActionResult DeleteUser(Guid userId)
        {
            try
            {
                _userManagerRepository.DeleteUser(userId);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("UserController->DeleteUser-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpGet]
        [Route("GetAllRoles")]
        public IActionResult GetAllRoles()
        {
            try
            {
                return Ok(_userManagerRepository.GetAllRoles());
            }
            catch (Exception ex)
            {
                _logger.Error("UserController->GetAllRoles-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpPost]
        [Route("AuthenticateUser")]        
        public IActionResult AuthenticateUser(UserViewModel userViewModel)
        {
            try
            {
                _logger.Info("UserController->AuthenticateUser-> Start : ");
                return Ok(_userManagerRepository.Authenticate(userViewModel));
            }
            catch (Exception ex)
            {
                _logger.Error("UserController->AuthenticateUser-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpPost]
        [Route("ChangePassword")]
        public IActionResult ChangePassword(UserViewModel userViewModel)
        {
            try
            {
                return Ok(_userManagerRepository.ResetPassword(userViewModel));
            }
            catch (Exception ex)
            {
                _logger.Error("UserController->AuthenticateUser-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }
    }
}
