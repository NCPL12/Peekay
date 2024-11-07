using Gama_Model.ViewModel;
using Gama_Utilities.Utility;
using Gama_WebAPI.Repository.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ProcedureReferenceController : ControllerBase
    {
        IProcedureReferenceRepository _procedureReferenceRepository;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(ProcedureReferenceController));

        public ProcedureReferenceController(IProcedureReferenceRepository procedureReferenceRepository)
        {
            _procedureReferenceRepository = procedureReferenceRepository;
        }

        [HttpGet]
        [Route("GetAllProcedureReferences")]
        public IActionResult GetAllProcedureReferences()
        {
            try
            {
                return Ok(_procedureReferenceRepository.GetAllProcedureReferences());
            }
            catch (Exception ex)
            {
                _logger.Error("ProcedureReferenceController->GetAllProcedureReferences-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpPut]
        public IActionResult UpdateProcedureReference(ProcedureReferenceViewModel procedureReferenceViewModel)
        {
            try
            {
                _procedureReferenceRepository.UpdateProcedureReference(procedureReferenceViewModel);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("ProcedureReferenceController->UpdateProcedureReference-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpPost]
        public IActionResult AddProcedureReference(ProcedureReferenceViewModel procedureReferenceViewModel)
        {
            try
            {
                _procedureReferenceRepository.AddProcedureReference(procedureReferenceViewModel);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("ProcedureReferenceController->AddProcedureReference-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }

        [HttpDelete]
        public IActionResult DeleteProcedureReference(int procedureReferenceId)
        {
            try
            {
                _procedureReferenceRepository.DeleteProcedureReference(procedureReferenceId);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.Error("ProcedureReferenceController->DeleteProcedureReference-> Exception : " + Logging.GetFullException(ex));
                return BadRequest();
            }
        }
    }
}
