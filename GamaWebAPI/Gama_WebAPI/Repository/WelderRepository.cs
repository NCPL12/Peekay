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
    public class WelderRepository : IWelderRepository
    {
        private RadiographyContext db = new RadiographyContext();
        private readonly IMapper _mapper;

        public WelderRepository(IMapper mapper)
        {
            _mapper = mapper;
        }
        public void AddWelder(WelderViewModel welderViewModel)
        {
            Welder welder = _mapper.Map<Welder>(welderViewModel);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.Welders.Add(welder);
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

        public void DeleteWelder(int id)
        {
            Welder welder = db.Welders.Find(id);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.Welders.Remove(welder);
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

        public List<WelderViewModel> GetAllWelders()
        {
            try
            {
                return _mapper.Map<List<Welder>, List<WelderViewModel>>(db.Welders.ToList());
            }
            catch (Exception)
            {
                throw;
            }
        }

        public WelderViewModel GetWelder(int id)
        {
            throw new NotImplementedException();
        }

        public void UpdateWelder(WelderViewModel welderModel)
        {
            Welder welder = _mapper.Map<Welder>(welderModel);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.Entry(welder).State = EntityState.Modified;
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

        public bool WelderExists(int id)
        {
            throw new NotImplementedException();
        }
    }
}
