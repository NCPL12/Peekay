using Gama_Model.ViewModel;
using Gama_WebAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Repository.Interface
{
    public interface IRemarkRepository
    {
        List<RemarkViewModel> GetAllRemarks();
        RemarkViewModel GetRemark(int id);
        void UpdateRemark(int id, RemarkViewModel remarkModel);
        void AddRemark(RemarkViewModel remarkModel);
        void DeleteRemark(int id);
        bool RemarkExists(int id);
    }
}
