using Gama_Model.ViewModel;
using Gama_WebAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Repository.Interface
{
    public interface IRetakeReasonRepository
    {
        List<RetakeReasonViewModel> GetAllRetakeReasons();
        RetakeReasonViewModel GetRetakeReason(int id);
        void UpdateRetakeReason(RetakeReasonViewModel retakeReasonModel);
        void AddRetakeReason(RetakeReasonViewModel retakeReasonModel);
        void DeleteRetakeReason(int id);
        bool RetakeReasonExists(int id);
    }
}
