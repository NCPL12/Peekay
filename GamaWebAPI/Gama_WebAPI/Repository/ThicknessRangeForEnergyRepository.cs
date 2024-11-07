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
    public class ThicknessRangeForEnergyRepository : IThicknessRangeForEnergyRepository
    {
        private RadiographyContext db = new RadiographyContext();
        private readonly IMapper _mapper;
        public ThicknessRangeForEnergyRepository(IMapper mapper)
        {
            _mapper = mapper;
        }

        public void AddThicknessRangeForEnergy(ThicknessRangeForEnergyViewModel thicknessRangeForEnergyModel)
        {
            ThicknessRangeForEnergy thicknessRangeForEnergy = _mapper.Map<ThicknessRangeForEnergy>(thicknessRangeForEnergyModel);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.ThicknessRangeForEnergies.Add(thicknessRangeForEnergy);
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

        public void DeleteThicknessRangeForEnergy(int id)
        {
            ThicknessRangeForEnergy thicknessRangeForEnergy = db.ThicknessRangeForEnergies.Find(id);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.ThicknessRangeForEnergies.Remove(thicknessRangeForEnergy);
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

        public List<ThicknessRangeForEnergyViewModel> GetAllThicknessRangeForEnergies()
        {
            try
            {
                List<ThicknessRangeForEnergyViewModel> thicknessRangeForEnergyViewModelList = new List<ThicknessRangeForEnergyViewModel>();

                foreach (ThicknessRangeForEnergy thicknessRangeForEnergy in db.ThicknessRangeForEnergies.Include(m=>m.Energy))
                {
                    ThicknessRangeForEnergyViewModel thicknessRangeForEnergyViewModel = _mapper.Map<ThicknessRangeForEnergyViewModel>(thicknessRangeForEnergy);
                    thicknessRangeForEnergyViewModel.EnergyName = thicknessRangeForEnergy.Energy.Name;
                    thicknessRangeForEnergyViewModelList.Add(thicknessRangeForEnergyViewModel);
                }

                return thicknessRangeForEnergyViewModelList;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public ThicknessRangeForEnergyViewModel GetThicknessRangeForEnergy(int id)
        {
            throw new NotImplementedException();
        }

        public bool ThicknessRangeForEnergyExists(int id)
        {
            throw new NotImplementedException();
        }

        public void UpdateThicknessRangeForEnergy(ThicknessRangeForEnergyViewModel thicknessRangeForEnergyModel)
        {
            ThicknessRangeForEnergy thicknessRangeForEnergy = _mapper.Map<ThicknessRangeForEnergy>(thicknessRangeForEnergyModel);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.Entry(thicknessRangeForEnergy).State = EntityState.Modified;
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
