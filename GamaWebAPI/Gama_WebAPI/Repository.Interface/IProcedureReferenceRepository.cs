using Gama_Model.ViewModel;
using Gama_WebAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Repository.Interface
{
    public interface IProcedureReferenceRepository
    {
        List<ProcedureReferenceViewModel> GetAllProcedureReferences();
        ProcedureReference GetProcedureReference(int id);
        void UpdateProcedureReference(ProcedureReferenceViewModel procedureReferenceModel);
        void AddProcedureReference(ProcedureReferenceViewModel procedureReferenceModel);
        void DeleteProcedureReference(int id);
        bool ProcedureReferenceExists(int id);
    }
}
