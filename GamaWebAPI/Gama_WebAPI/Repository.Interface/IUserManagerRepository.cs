using Gama_Model.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Repository.Interface
{
    public interface IUserManagerRepository
    {
        #region # User
        List<UserViewModel> GetAllUsers();
        UserViewModel GetUser(Guid id);
        void UpdateUser(UserViewModel userViewModel);
        void AddUser(UserViewModel userViewModel);
        void DeleteUser(Guid id);
        #endregion

        #region #Role
        List<RoleViewModel> GetAllRoles();
        #endregion

        #region #Authentication
        UserViewModel Authenticate(UserViewModel userViewModel);
        bool ResetPassword(UserViewModel userViewModel);
        #endregion
    }
}
