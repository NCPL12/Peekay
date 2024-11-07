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
    public class EnergyRepository : IEnergyRepository
    {
        private RadiographyContext db = new RadiographyContext();
        private readonly IMapper _mapper;

        public EnergyRepository(IMapper mapper)
        {
            _mapper = mapper;
        }

        public void AddEnergy(EnergyViewModel energyModel)
        {
            Energy energy = _mapper.Map<Energy>(energyModel);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.Energies.Add(energy);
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

        public void DeleteEnergy(int id)
        {
            Energy energy = db.Energies.Find(id);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.Energies.Remove(energy);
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

        public bool EnergyExists(int id)
        {
            throw new NotImplementedException();
        }

        public bool EnergyValueExists(EnergyViewModel energyModel)
        {
            throw new NotImplementedException();
        }

        public List<EnergyViewModel> GetAllEnergies()
        {
            try
            {
                return _mapper.Map<List<Energy>, List<EnergyViewModel>>(db.Energies.ToList());
            }
            catch (Exception)
            {
                throw;
            }
        }

        public EnergyViewModel GetEnergy(int id)
        {
            throw new NotImplementedException();
        }

        public void UpdateEnergy(EnergyViewModel energyModel)
        {
            Energy energy = _mapper.Map<Energy>(energyModel);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.Entry(energy).State = EntityState.Modified;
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
