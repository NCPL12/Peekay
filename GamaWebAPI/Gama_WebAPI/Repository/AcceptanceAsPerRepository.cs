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
    public class AcceptanceAsPerRepository : IAcceptanceAsPerRepository
    {
        private RadiographyContext db = new RadiographyContext();
        private readonly IMapper _mapper;

        public AcceptanceAsPerRepository(IMapper mapper)
        {
            _mapper = mapper;
        }
        public bool AcceptanceAsPerExists(int id)
        {
            throw new NotImplementedException();
        }

        public bool AcceptanceAsPerValueExists(AcceptanceAsPerViewModel acceptanceAsPerModel)
        {
            throw new NotImplementedException();
        }

        public void AddAcceptanceAsPer(AcceptanceAsPerViewModel acceptanceAsPerModel)
        {
            AcceptanceAsPer acceptanceAsPer = _mapper.Map<AcceptanceAsPer>(acceptanceAsPerModel);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.AcceptanceAsPers.Add(acceptanceAsPer);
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

        public void DeleteAcceptanceAsPer(int id)
        {
            AcceptanceAsPer acceptanceAsPer = db.AcceptanceAsPers.Find(id);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.AcceptanceAsPers.Remove(acceptanceAsPer);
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

        public AcceptanceAsPerViewModel GetAcceptanceAsPer(int id)
        {
            throw new NotImplementedException();
        }

        public List<AcceptanceAsPerViewModel> GetAllAcceptanceAsPer()
        {
            try
            {
                return _mapper.Map<List<AcceptanceAsPer>, List<AcceptanceAsPerViewModel>>(db.AcceptanceAsPers.ToList());
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UpdateAcceptanceAsPer(AcceptanceAsPerViewModel acceptanceAsPerModel)
        {
            AcceptanceAsPer acceptanceAsPer = _mapper.Map<AcceptanceAsPer>(acceptanceAsPerModel);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.Entry(acceptanceAsPer).State = EntityState.Modified;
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
