using AutoMapper;
using Gama_Model.ViewModel;
using Gama_WebAPI.Models;
using Gama_WebAPI.Repository.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Repository
{
    public class CoverageRepository : ICoverageRepository
    {
        private RadiographyContext db = new RadiographyContext();
        private readonly IMapper _mapper;

        public CoverageRepository(IMapper mapper)
        {
            _mapper = mapper;
        }

        public void AddCoverage(CoverageViewModel coverageModel)
        {
            Coverage coverage = _mapper.Map<Coverage>(coverageModel);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.Coverages.Add(coverage);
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

        public bool CoverageExists(int id)
        {
            throw new NotImplementedException();
        }

        public bool CoverageNameExists(CoverageViewModel coverageModel)
        {
            throw new NotImplementedException();
        }

        public async Task DeleteCoverage(int id)
        {
            Coverage coverage = await db.Coverages.FindAsync(id);
            db.Coverages.Remove(coverage);

            #region # Get the changes and add it to DB
            UserManagerRepository userManagerRepository = new UserManagerRepository(_mapper);
            UserViewModel user = userManagerRepository.GetUser(new Guid("4117F93E-D4E4-4BA0-89D2-20C20A498D0A"));
            List<ChangeViewModel> changes = Utility.GetChangeLog(db, "Coverage", user.FriendlyName, "Updated");
            foreach (ChangeViewModel changeViewModel in changes)
            {
                Change change = _mapper.Map<Change>(changeViewModel);
                db.Changes.Add(change);
            }
            #endregion

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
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

        public List<CoverageViewModel> GetAllCoverages()
        {
            try
            {
                return _mapper.Map<List<Coverage>, List<CoverageViewModel>>(db.Coverages.ToList());
            }
            catch (Exception)
            {
                throw;
            }
        }

        public CoverageViewModel GetCoverage(int id)
        {
            throw new NotImplementedException();
        }

        public async Task UpdateCoverage(CoverageViewModel coverageModel)
        {
            Coverage coverage = _mapper.Map<Coverage>(coverageModel);

            #region # Get the changes and add it to DB
            UserManagerRepository userManagerRepository = new UserManagerRepository(_mapper);
            UserViewModel user = userManagerRepository.GetUser(coverageModel.UserId);
            var oldValue = await db.Coverages.FindAsync(coverageModel.ID);
            db.Entry(oldValue).CurrentValues.SetValues(coverage);
            List<ChangeViewModel> changes = Utility.GetChangeLog(db, "Coverage", user.FriendlyName, "Updated");
            foreach (ChangeViewModel changeViewModel in changes)
            {
                Change change = _mapper.Map<Change>(changeViewModel);
                db.Changes.Add(change);
            }
            #endregion

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.SaveChanges();
                    dbContextTransaction.Commit();
                }
                catch (Exception)
                {
                    dbContextTransaction.Rollback();
                    throw;
                }
            }
        }
    }
}
