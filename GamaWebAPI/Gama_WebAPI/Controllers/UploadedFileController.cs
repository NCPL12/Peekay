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
    public class UploadedFileController : ControllerBase
    {
        IUploadedFileRepository _uploadedFileRepository;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(UploadedFileController));

        public UploadedFileController(IUploadedFileRepository uploadedFileRepository)
        {
            _uploadedFileRepository = uploadedFileRepository;
        }

        [HttpPost]
        public IActionResult AddUploadedFile(UploadedFileViewModel uploadedFileViewModel)
        {
            try
            {
                return Ok(_uploadedFileRepository.AddUploadedFile(uploadedFileViewModel));
            }
            catch (Exception ex)
            {
                _logger.Error("UploadedFileController->AddUploadedFile-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpDelete]
        public IActionResult DeleteUploadedFile(int fileId)
        {
            try
            {
                _uploadedFileRepository.DeleteUploadedFile(fileId);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("UploadedFileController->DeleteUploadedFile-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }
    }
}
