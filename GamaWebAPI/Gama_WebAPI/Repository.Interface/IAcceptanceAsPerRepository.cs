using Gama_Model.ViewModel;
using Gama_WebAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Repository.Interface
{
    public interface IAcceptanceAsPerRepository
    {
        List<AcceptanceAsPerViewModel> GetAllAcceptanceAsPer();
        AcceptanceAsPerViewModel GetAcceptanceAsPer(int id);
        void UpdateAcceptanceAsPer(AcceptanceAsPerViewModel acceptanceAsPerModel);
        void AddAcceptanceAsPer(AcceptanceAsPerViewModel acceptanceAsPerModel);
        void DeleteAcceptanceAsPer(int id);
        bool AcceptanceAsPerExists(int id);
        bool AcceptanceAsPerValueExists(AcceptanceAsPerViewModel acceptanceAsPerModel);
    }
}
