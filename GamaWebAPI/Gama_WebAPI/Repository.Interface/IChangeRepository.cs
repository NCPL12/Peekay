using Gama_Model.ViewModel;
using Gama_WebAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Repository.Interface
{
    public interface IChangeRepository
    {
        List<ChangeViewModel> GetAllChanges(int foundryId = -1, DateTime? fromDate = null, DateTime? toDate = null);
        ChangeViewModel GetChange(int id);
        void UpdateChange(int id, ChangeViewModel changeModel);
        void AddChange(ChangeViewModel changeModel);
        void DeleteChange(int id);
    }
}
