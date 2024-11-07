using AutoMapper;
using Gama_Model.ViewModel;
using Gama_WebAPI.Models;
using Gama_WebAPI.Repository.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Repository
{
    public class UserManagerRepository : IUserManagerRepository
    {
        private RadiographyContext db = new RadiographyContext();
        private readonly IMapper _mapper;
        static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(UserManagerRepository));

        public UserManagerRepository(IMapper mapper)
        {
            _mapper = mapper;
        }

        public void AddUser(UserViewModel userViewModel)
        {
            User user = _mapper.Map<User>(userViewModel);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    user.CreatedDate = DateTime.Now;
                    user.LastLoginDate = DateTime.Now;
                    user.UserId = Guid.NewGuid();
                    user.Password = BCrypt.Net.BCrypt.HashPassword(userViewModel.Password);
                    db.Users.Add(user);
                    db.SaveChanges();

                    //Create/Update user Role
                    userViewModel.UserId = user.UserId;
                    CreateUpdateDeleteUserRole(userViewModel, dbContextTransaction, db);

                    dbContextTransaction.Commit();
                }
                catch (Exception ex)
                {
                    dbContextTransaction.Rollback();
                    throw;
                }
            }
        }

        public void DeleteUser(Guid id)
        {
            User user = db.Users.Where(u => u.UserId == id).Include(um => um.UserRoleMappings).FirstOrDefault();

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    foreach (UserRoleMapping ur in user.UserRoleMappings)
                    {
                        db.UserRoleMappings.Remove(ur);
                        db.SaveChanges();
                    }

                    db.Users.Remove(user);
                    db.SaveChanges();

                    dbContextTransaction.Commit();
                }
                catch (Exception ex)
                {
                    dbContextTransaction.Rollback();
                    throw;
                }
            }
        }

        public List<RoleViewModel> GetAllRoles()
        {
            try
            {
                return _mapper.Map<List<Role>, List<RoleViewModel>>(db.Roles.ToList());
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<UserViewModel> GetAllUsers()
        {
            try
            {
                List<UserViewModel> users = new List<UserViewModel>();

                foreach (User user in db.Users.Include(ur => ur.UserRoleMappings).ThenInclude(r => r.Role).ToList())
                {
                    UserViewModel userViewModel = _mapper.Map<UserViewModel>(user);
                    userViewModel.RoleName = user.UserRoleMappings.FirstOrDefault().Role.RoleName;
                    userViewModel.FoundryName = user.FoundryId > 0 ? db.Foundries.Where(m => m.ID == user.FoundryId).FirstOrDefault().FoundryName : "";
                    userViewModel.CustomerName = user.CustomerId > 0 ? db.Customers.Where(m => m.ID == user.CustomerId).FirstOrDefault().CustomerName : "";
                    userViewModel.Password = string.Empty;

                    users.Add(userViewModel);
                }
                return users;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public UserViewModel GetUser(Guid id)
        {
            UserViewModel userViewModel = new UserViewModel();
            try
            {
                User user = db.Users.Where(e => e.UserId == id).Include(ur => ur.UserRoleMappings).ThenInclude(r => r.Role).FirstOrDefault();
                userViewModel = _mapper.Map<UserViewModel>(user);
                userViewModel.RoleName = user.UserRoleMappings.FirstOrDefault().Role.RoleName;
                userViewModel.FoundryName = user.FoundryId > 0 ? db.Foundries.Where(m => m.ID == user.FoundryId).FirstOrDefault().FoundryName : "";
                userViewModel.CustomerName = user.CustomerId > 0 ? db.Customers.Where(m => m.ID == user.CustomerId).FirstOrDefault().CustomerName : "";
                userViewModel.IsUserAuthenticated = true;
            }
            catch (Exception)
            {
                throw;
            }

            return userViewModel;
        }

        public int? GetFoundryIDForUser(UserViewModel userViewModel)
        {
            if ((new String[] { "admin", "managing director" }).Contains(userViewModel.RoleName.ToLower()))
                return null;
            else
                return userViewModel.FoundryId;
        }

        public void UpdateUser(UserViewModel userViewModel)
        {
            User user = _mapper.Map<User>(userViewModel);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    if (!string.IsNullOrEmpty(userViewModel.Password))
                        user.Password = BCrypt.Net.BCrypt.HashPassword(userViewModel.Password);
                    db.Entry(user).State = EntityState.Modified;
                    db.SaveChanges();

                    //Create/Update user Role
                    CreateUpdateDeleteUserRole(userViewModel, dbContextTransaction, db);

                    dbContextTransaction.Commit();
                }
                catch (Exception)
                {
                    dbContextTransaction.Rollback();
                    throw;
                }
            }
        }

        public void CreateUpdateDeleteUserRole(UserViewModel userViewModel, IDbContextTransaction transaction, RadiographyContext radiographyContext)
        {
            UserRoleMapping userRoleMapping = db.UserRoleMappings.Where(m => m.UserId == userViewModel.UserId).FirstOrDefault();

            if (userRoleMapping != null)
            {
                userRoleMapping.RoleId = userViewModel.RoleId;
                db.Entry(userRoleMapping).State = EntityState.Modified;
                db.SaveChanges();
            }
            else
            {
                UserRoleMapping urMapping = new UserRoleMapping
                {
                    RoleId = userViewModel.RoleId,
                    UserId = userViewModel.UserId,
                    UserRoleId = Guid.NewGuid()
                };
                radiographyContext.UserRoleMappings.Add(urMapping);
                radiographyContext.SaveChanges();
            }
        }

        public UserViewModel Authenticate(UserViewModel userViewModel)
        {
            try
            {
                if (db.Users.Count(e => e.UserName == userViewModel.UserName) > 0)
                {
                    User user = db.Users.Where(e => e.UserName == userViewModel.UserName).Include(ur => ur.UserRoleMappings).ThenInclude(r => r.Role).FirstOrDefault();

                    if (BCrypt.Net.BCrypt.Verify(userViewModel.Password, user.Password))
                    {
                        userViewModel = _mapper.Map<UserViewModel>(user);
                        userViewModel.RoleName = user.UserRoleMappings.FirstOrDefault().Role.RoleName;
                        userViewModel.FoundryName = user.FoundryId > 0 ? db.Foundries.Where(m => m.ID == user.FoundryId).FirstOrDefault().FoundryName : "";
                        userViewModel.CustomerName = user.CustomerId > 0 ? db.Customers.Where(m => m.ID == user.CustomerId).FirstOrDefault().CustomerName : "";
                        userViewModel.IsUserAuthenticated = true;
                        _logger.Info("UserController->AuthenticateUser-> authenticated : ");
                    }
                    else
                        userViewModel.IsUserAuthenticated = false;
                }
                else
                    userViewModel.IsUserAuthenticated = false;
            }
            catch (Exception)
            {
                throw;
            }

            _logger.Info("UserController->AuthenticateUser-> Complete : ");

            return userViewModel;
        }

        public bool ResetPassword(UserViewModel userViewModel)
        {
            if (db.Users.Count(e => e.UserName == userViewModel.UserName) > 0)
            {
                using (var dbContextTransaction = db.Database.BeginTransaction())
                {
                    try
                    {
                        User user = db.Users.Where(m => m.UserName == userViewModel.UserName).FirstOrDefault();
                        if (BCrypt.Net.BCrypt.Verify(userViewModel.OldPassword, user.Password))
                        {
                            user.Password = BCrypt.Net.BCrypt.HashPassword(userViewModel.Password);

                            db.Entry(user).State = EntityState.Modified;
                            db.SaveChanges();
                            dbContextTransaction.Commit();

                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                    catch (Exception)
                    {
                        dbContextTransaction.Rollback();
                        throw;
                    }
                }
            }

            return false;
        }
    }
}
