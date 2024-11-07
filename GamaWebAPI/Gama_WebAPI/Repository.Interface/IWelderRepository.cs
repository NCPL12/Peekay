using Gama_Model.ViewModel;
using Gama_WebAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Repository.Interface
{
    public interface IWelderRepository
    {
        List<WelderViewModel> GetAllWelders();
        WelderViewModel GetWelder(int id);
        void UpdateWelder(WelderViewModel welderModel);
        void AddWelder(WelderViewModel welderViewModel);
        void DeleteWelder(int id);
        bool WelderExists(int id);
    }
}
