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
    public class FoundryRepository : IFoundryRepository
    {
        private RadiographyContext db = new RadiographyContext();
        private readonly IMapper _mapper;

        public FoundryRepository(IMapper mapper)
        {
            _mapper = mapper;
        }

        public void AddFoundry(FoundryViewModel foundryModel)
        {
            Foundry foundry = _mapper.Map<Foundry>(foundryModel);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.Foundries.Add(foundry);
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

        public void DeleteFoundry(int id)
        {
            Foundry foundry = db.Foundries.Find(id);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.Foundries.Remove(foundry);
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

        public bool FoundryExists(int id)
        {
            throw new NotImplementedException();
        }

        public List<FoundryViewModel> GetAllFoundries()
        {
            try
            {
                return _mapper.Map<List<Foundry>, List<FoundryViewModel>>(db.Foundries.ToList());
            }
            catch (Exception)
            {
                throw;
            }
        }

        public FoundryViewModel GetFoundry(int id)
        {
            try
            {
                Foundry foundry = db.Foundries.Find(id);
                FoundryViewModel foundryViewModel = _mapper.Map<FoundryViewModel>(foundry);
                return foundryViewModel;
            }
            catch (Exception)
            {

                throw;
            }
        }

        public void UpdateFoundry(FoundryViewModel foundryModel)
        {
            Foundry foundry = _mapper.Map<Foundry>(foundryModel);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.Entry(foundry).State = EntityState.Modified;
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
