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
    public class RetakeReasonRepository : IRetakeReasonRepository
    {
        private RadiographyContext db = new RadiographyContext();
        private readonly IMapper _mapper;
        public RetakeReasonRepository(IMapper mapper)
        {
            _mapper = mapper;
        }

        public void AddRetakeReason(RetakeReasonViewModel retakeReasonModel)
        {
            RetakeReason retakeReason = _mapper.Map<RetakeReason>(retakeReasonModel);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.RetakeReasons.Add(retakeReason);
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

        public void DeleteRetakeReason(int id)
        {
            RetakeReason retakeReason = db.RetakeReasons.Find(id);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.RetakeReasons.Remove(retakeReason);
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

        public List<RetakeReasonViewModel> GetAllRetakeReasons()
        {
            try
            {
                return _mapper.Map<List<RetakeReason>, List<RetakeReasonViewModel>>(db.RetakeReasons.ToList());
            }
            catch (Exception)
            {
                throw;
            }
        }

        public RetakeReasonViewModel GetRetakeReason(int id)
        {
            throw new NotImplementedException();
        }

        public bool RetakeReasonExists(int id)
        {
            throw new NotImplementedException();
        }

        public void UpdateRetakeReason(RetakeReasonViewModel retakeReasonModel)
        {
            RetakeReason retakeReason = _mapper.Map<RetakeReason>(retakeReasonModel);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.Entry(retakeReason).State = EntityState.Modified;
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
