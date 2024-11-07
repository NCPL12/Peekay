using AutoMapper;
using Gama_Model.ViewModel;
using Gama_WebAPI.Models;
using Gama_WebAPI.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Repository
{
    public class ChangeRepository : IChangeRepository
    {
        private RadiographyContext db = new RadiographyContext();
        private readonly IMapper _mapper;

        public ChangeRepository(IMapper mapper)
        {
            _mapper = mapper;
        }

        public void AddChange(ChangeViewModel changeModel)
        {
            Change change = _mapper.Map<Change>(changeModel);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.Changes.Add(change);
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

        public void DeleteChange(int id)
        {
            throw new NotImplementedException();
        }

        public List<ChangeViewModel> GetAllChanges(int foundryId = -1, DateTime? fromDate = null, DateTime? toDate = null)
        {
            
            try
            {
                if (fromDate != default(DateTime))
                    fromDate = ((DateTime)fromDate).Date;
                else
                    fromDate = null;

                if (toDate != default(DateTime))
                    toDate = ((DateTime)toDate).Date.AddDays(1);
                else
                    toDate = null;

                var changes = db.Changes.AsQueryable();


                if (fromDate != null)
                {
                    changes = changes.Where(p => p.When >= fromDate);
                }

                if (toDate != null)
                {
                    changes = changes.Where(p => p.When <= toDate);
                }

                if (foundryId != -1)
                {
                    UserManagerRepository userManagerRepository = new UserManagerRepository(_mapper);
                    List<UserViewModel> users = userManagerRepository.GetAllUsers();

                    List<UserViewModel> AllFoundryUsers = users
                                        .Where(p => !(new List<String>() { "admin", "managing director" })
                                                     .Contains(p.RoleName.ToLower()))
                                        .Select(p => p).ToList();

                    //fetch from database before further filtering
                    changes = changes.ToList().Where(p => AllFoundryUsers
                                                            .Where(r => r.FriendlyName == p.ByWhom &&
                                                                        r.FoundryId == foundryId)
                                                            .Count() > 0).AsQueryable();
                }

                return _mapper.Map<List<Change>, List<ChangeViewModel>>(changes.ToList());
            }
            catch (Exception)
            {

                throw;
            }
        }

        public ChangeViewModel GetChange(int id)
        {
            throw new NotImplementedException();
        }

        public void UpdateChange(int id, ChangeViewModel changeModel)
        {
            throw new NotImplementedException();
        }
    }
}
