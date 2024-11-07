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
    public class FixedPatternTemplateRepository : IFixedPatternTemplateRepository
    {
        private RadiographyContext db = new RadiographyContext();
        private readonly IMapper _mapper;

        public FixedPatternTemplateRepository(IMapper mapper)
        {
            _mapper = mapper;
        }

        public void AddFixedPatternTemplate(FixedPatternTemplateViewModel fixedPatternTemplateModel)
        {
            FixedPatternTemplate fixedPatternTemplate = _mapper.Map<FixedPatternTemplate>(fixedPatternTemplateModel);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.FixedPatternTemplates.Add(fixedPatternTemplate);
                    db.SaveChanges();

                    fixedPatternTemplateModel.ID = fixedPatternTemplate.ID;

                    //Create all template rows
                    CreateUpdateDeleteFPTemplateRows(fixedPatternTemplateModel, dbContextTransaction, db);

                    dbContextTransaction.Commit();
                }
                catch (Exception ex)
                {
                    dbContextTransaction.Rollback();
                    throw;
                }
            }
        }

        public void DeleteFixedPatternTemplate(int id)
        {
            FixedPatternTemplate fixedPatternTemplate = db.FixedPatternTemplates.Find(id);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.FixedPatternTemplates.Remove(fixedPatternTemplate);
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

        public bool FixedPatternTemplateExists(int id)
        {
            throw new NotImplementedException();
        }

        public List<FixedPatternTemplateViewModel> GetAllFixedPatternTemplates(int fixedPatternID)
        {
            try
            {
                return _mapper.Map<List<FixedPatternTemplate>, List<FixedPatternTemplateViewModel>>(db.FixedPatternTemplates.Where(fpt => fpt.FixedPatternID == fixedPatternID).Include(c => c.Coverage)
                     .Include(fp => fp.FixedPattern).ThenInclude(cu => cu.Customer).Include(fptr => fptr.FPTemplateRows).ThenInclude(fs => fs.FilmSize).ToList());
            }
            catch (Exception)
            {
                throw;
            }
        }

        public FixedPatternTemplateViewModel GetFixedPatternTemplate(int id)
        {
            throw new NotImplementedException();
        }

        public List<FPTemplateRowViewModel> UpdateFixedPatternTemplate(FixedPatternTemplateViewModel fixedPatternTemplateModel)
        {
            List<FPTemplateRow> fPTemplateRows = new List<FPTemplateRow>();

            FixedPatternTemplate fixedPatternTemplate = _mapper.Map<FixedPatternTemplate>(fixedPatternTemplateModel);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    if (db.FixedPatternTemplates.Where(fp => fp.CoverageID == fixedPatternTemplateModel.CoverageID && fp.FixedPatternID == fixedPatternTemplateModel.FixedPatternID).AsNoTracking().Count() > 0)
                    {
                        if (fixedPatternTemplate.ID <= 0)
                        {
                            fixedPatternTemplate.ID = db.FixedPatternTemplates.Where(fp => fp.CoverageID == fixedPatternTemplateModel.CoverageID && fp.FixedPatternID == fixedPatternTemplateModel.FixedPatternID).AsNoTracking().FirstOrDefault().ID;
                            fixedPatternTemplateModel.ID = fixedPatternTemplate.ID;
                        }
                        db.Entry(fixedPatternTemplate).State = EntityState.Modified;
                        db.SaveChanges();
                    }
                    else
                    {
                        fixedPatternTemplate.ID = 0;
                        db.FixedPatternTemplates.Add(fixedPatternTemplate);
                        db.SaveChanges();

                        fixedPatternTemplateModel.ID = fixedPatternTemplate.ID;
                    }

                    //Create all template rows
                    CreateUpdateDeleteFPTemplateRows(fixedPatternTemplateModel, dbContextTransaction, db);

                    dbContextTransaction.Commit();

                    return _mapper.Map<List<FPTemplateRow>, List<FPTemplateRowViewModel>>(db.FPTemplateRows.Where(fpt => fpt.FixedPatternTemplateID == fixedPatternTemplateModel.ID).Include(fs => fs.FilmSize).ToList());
                }
                catch (Exception)
                {
                    dbContextTransaction.Rollback();
                    throw;
                }
            }
        }

        public void CreateUpdateDeleteFPTemplateRows(FixedPatternTemplateViewModel fixedPatternTemplateModel, IDbContextTransaction transaction, RadiographyContext radiographyContext)
        {
            //Added
            foreach (FPTemplateRowViewModel fPTemplateRowViewModel in fixedPatternTemplateModel.Added)
            {
                FPTemplateRow fPTemplateRow = _mapper.Map<FPTemplateRow>(fPTemplateRowViewModel);
                fPTemplateRow.FixedPatternTemplateID = fixedPatternTemplateModel.ID;
                fPTemplateRow.FilmSize = null;
                fPTemplateRow.ID = 0;
                fPTemplateRow.Thickness = fPTemplateRowViewModel.ThicknessRange.Contains("-") ? Convert.ToInt32(fPTemplateRowViewModel.ThicknessRange.Split('-').ToList().Select(p => int.Parse(p.Trim())).Max()) : Convert.ToInt32(fPTemplateRowViewModel.ThicknessRange);
                radiographyContext.FPTemplateRows.Add(fPTemplateRow);
                radiographyContext.SaveChanges();
            }

            //Deleted
            foreach (FPTemplateRowViewModel fPTemplateRowViewModel in fixedPatternTemplateModel.Deleted)
            {
                FPTemplateRow fPTemplateRow = _mapper.Map<FPTemplateRow>(fPTemplateRowViewModel);
                fPTemplateRow.FixedPatternTemplateID = fixedPatternTemplateModel.ID;
                fPTemplateRow.FilmSize = null;
                radiographyContext.FPTemplateRows.Remove(fPTemplateRow);
                radiographyContext.SaveChanges();
            }

            //Updated
            foreach (FPTemplateRowViewModel fPTemplateRowViewModel in fixedPatternTemplateModel.Changed)
            {
                if (fPTemplateRowViewModel.ID == 0)
                {
                    FPTemplateRow fPTemplateRow = _mapper.Map<FPTemplateRow>(fPTemplateRowViewModel);
                    fPTemplateRow.FixedPatternTemplateID = fixedPatternTemplateModel.ID;
                    fPTemplateRow.FilmSize = null;
                    fPTemplateRow.ID = 0;
                    fPTemplateRow.Thickness = fPTemplateRowViewModel.ThicknessRange.Contains("-") ? Convert.ToInt32(fPTemplateRowViewModel.ThicknessRange.Split('-').ToList().Select(p => int.Parse(p.Trim())).Max()) : Convert.ToInt32(fPTemplateRowViewModel.ThicknessRange);
                    radiographyContext.FPTemplateRows.Add(fPTemplateRow);
                    radiographyContext.SaveChanges();
                }
                else
                {
                    FPTemplateRow fPTemplateRow = _mapper.Map<FPTemplateRow>(fPTemplateRowViewModel);
                    fPTemplateRow.FixedPatternTemplateID = fixedPatternTemplateModel.ID;
                    fPTemplateRow.Thickness = fPTemplateRowViewModel.ThicknessRange.Contains("-") ? Convert.ToInt32(fPTemplateRowViewModel.ThicknessRange.Split('-').ToList().Select(p => int.Parse(p.Trim())).Max()) : Convert.ToInt32(fPTemplateRowViewModel.ThicknessRange);
                    radiographyContext.Entry(fPTemplateRow).State = EntityState.Modified;
                }
            }

            radiographyContext.SaveChanges();
        }

        public List<FPTemplateRowViewModel> GetFPTemplateRowsForCoverage(int fixedPatternID, int coverageID)
        {
            List<FPTemplateRowViewModel> fPTemplateRows = new List<FPTemplateRowViewModel>();

            FixedPatternTemplate fixedPatternTemplate = db.FixedPatternTemplates.Where(f => f.FixedPatternID == fixedPatternID && f.CoverageID == coverageID).FirstOrDefault();
            if (fixedPatternTemplate != null)
                return _mapper.Map<List<FPTemplateRow>, List<FPTemplateRowViewModel>>(db.FPTemplateRows.Where(fpt => fpt.FixedPatternTemplateID == fixedPatternTemplate.ID).Include(fs => fs.FilmSize).ToList());
            else
                return fPTemplateRows;
        }
    }
}

