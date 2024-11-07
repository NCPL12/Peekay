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
    public class TechnicianRepository : ITechnicianRepository
    {
        private RadiographyContext db = new RadiographyContext();
        private readonly IMapper _mapper;
        public TechnicianRepository(IMapper mapper)
        {
            _mapper = mapper;
        }
        public void AddTechnician(TechnicianViewModel technicianModel)
        {
            Technician technician = _mapper.Map<Technician>(technicianModel);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.Technicians.Add(technician);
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

        public void DeleteTechnician(int id)
        {
            Technician technician = db.Technicians.Find(id);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.Technicians.Remove(technician);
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

        public List<TechnicianViewModel> GetAllTechnicians()
        {
            try
            {
                return _mapper.Map<List<Technician>, List<TechnicianViewModel>>(db.Technicians.ToList());
            }
            catch (Exception)
            {
                throw;
            }
        }

        public TechnicianViewModel GetTechnician(int id)
        {
            throw new NotImplementedException();
        }

        public bool TechnicianExists(int id)
        {
            throw new NotImplementedException();
        }

        public void UpdateTechnician(TechnicianViewModel technicianModel)
        {
            Technician technician = _mapper.Map<Technician>(technicianModel);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.Entry(technician).State = EntityState.Modified;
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
