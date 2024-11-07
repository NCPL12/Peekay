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
    public class ObservationRepository : IObservationRepository
    {
        private RadiographyContext db = new RadiographyContext();
        private readonly IMapper _mapper;
        public ObservationRepository(IMapper mapper)
        {
            _mapper = mapper;
        }

        public void AddObservation(ObservationViewModel observationModel)
        {
            Observation observation = _mapper.Map<Observation>(observationModel);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.Observations.Add(observation);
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

        public void DeleteObservation(int id)
        {
            Observation observation = db.Observations.Find(id);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.Observations.Remove(observation);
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

        public List<ObservationViewModel> GetAllObservations()
        {
            try
            {
                return _mapper.Map<List<Observation>, List<ObservationViewModel>>(db.Observations.ToList());
            }
            catch (Exception)
            {
                throw;
            }
        }

        public ObservationViewModel GetObservation(int id)
        {
            throw new NotImplementedException();
        }

        public bool ObservationExists(int id)
        {
            throw new NotImplementedException();
        }

        public void UpdateObservation(ObservationViewModel observationModel)
        {
            Observation observation = _mapper.Map<Observation>(observationModel);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.Entry(observation).State = EntityState.Modified;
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
