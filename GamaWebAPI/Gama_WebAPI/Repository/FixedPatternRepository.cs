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
    public class FixedPatternRepository : IFixedPatternRepository
    {
        private RadiographyContext db = new RadiographyContext();
        private readonly IMapper _mapper;

        public FixedPatternRepository(IMapper mapper)
        {
            _mapper = mapper;
        }

        public void AddFixedPattern(FixedPatternViewModel fixedPatternModel)
        {
            FixedPattern fixedPattern = _mapper.Map<FixedPattern>(fixedPatternModel);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.FixedPatterns.Add(fixedPattern);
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

        public bool DeleteFixedPattern(int id)
        {
            FixedPattern fixedPattern = db.FixedPatterns.Where(fp => fp.ID == id).Include(rg => rg.RGReports).Include(fpt => fpt.FixedPatternTemplates).ThenInclude(fptRows => fptRows.FPTemplateRows).FirstOrDefault();

            if (fixedPattern != null)
            {
                using (var dbContextTransaction = db.Database.BeginTransaction())
                {
                    try
                    {
                        if (fixedPattern.RGReports != null && fixedPattern.RGReports.Count > 0)
                        {
                            return false;
                        }
                        else
                        {
                            foreach (FixedPatternTemplate fixedPatternTemplate in fixedPattern.FixedPatternTemplates)
                            {
                                foreach (FPTemplateRow fPTemplateRow in fixedPatternTemplate.FPTemplateRows)
                                {
                                    db.FPTemplateRows.Remove(fPTemplateRow);
                                    db.SaveChanges();
                                }

                                db.FixedPatternTemplates.Remove(fixedPatternTemplate);
                                db.SaveChanges();
                            }

                            db.FixedPatterns.Remove(fixedPattern);
                            db.SaveChanges();

                            dbContextTransaction.Commit();

                            return true;
                        }
                    }
                    catch (Exception ex)
                    {
                        dbContextTransaction.Rollback();
                        throw;
                    }
                }
            }
            else
                return true;
        }

        public bool FixedPatternExists(int id, string fpNo)
        {
            if (id > 0)
                return db.FixedPatterns.Count(e => e.FPNo.Trim() == fpNo.Trim() && e.ID != id) > 0;
            else
                return db.FixedPatterns.Count(e => e.FPNo.Trim() == fpNo.Trim()) > 0;
        }

        public List<FixedPatternViewModel> GetAllFixedPatterns(Guid userId)
        {
            #region # Get foundry ID for logged In user
            UserManagerRepository userManagerRepository = new UserManagerRepository(_mapper);
            UserViewModel user = userManagerRepository.GetUser(userId);
            var foundryID = userManagerRepository.GetFoundryIDForUser(user);
            #endregion

            try
            {
                List<FixedPatternViewModel> fixedPatterns = new List<FixedPatternViewModel>();
                foreach (FixedPattern fixedPattern in db.FixedPatterns.Include(m => m.Customer).ThenInclude(f => f.Foundry).Where(p => p.Customer.Foundry.ID == (foundryID ?? p.Customer.Foundry.ID)))
                {
                    FixedPatternViewModel fixedPatternViewModel = new FixedPatternViewModel();
                    fixedPatternViewModel.ID = fixedPattern.ID;
                    fixedPatternViewModel.FPNo = fixedPattern.FPNo;
                    fixedPatternViewModel.CustomerID = fixedPattern.CustomerID;
                    fixedPatternViewModel.Description = fixedPattern.Description;
                    fixedPatternViewModel.CustomerName = fixedPattern.Customer.CustomerName;
                    fixedPatterns.Add(fixedPatternViewModel);
                }
                return fixedPatterns;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public FixedPatternViewModel GetFixedPattern(int id)
        {
            try
            {
                FixedPattern fixedPattern = db.FixedPatterns.Find(id);
                FixedPatternViewModel fixedPatternViewModel = _mapper.Map<FixedPatternViewModel>(fixedPattern);
                return fixedPatternViewModel;
            }
            catch (Exception)
            {

                throw;
            }
        }

        public void UpdateFixedPattern(FixedPatternViewModel fixedPatternModel)
        {
            FixedPattern fixedPattern = _mapper.Map<FixedPattern>(fixedPatternModel);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.Entry(fixedPattern).State = EntityState.Modified;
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
