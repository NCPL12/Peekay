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
    public class ProcedureReferenceRepository : IProcedureReferenceRepository
    {
        private RadiographyContext db = new RadiographyContext();
        private readonly IMapper _mapper;
        public ProcedureReferenceRepository(IMapper mapper)
        {
            _mapper = mapper;
        }
        public void AddProcedureReference(ProcedureReferenceViewModel procedureReferenceModel)
        {
            ProcedureReference procedureReference = _mapper.Map<ProcedureReference>(procedureReferenceModel);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.ProcedureReferences.Add(procedureReference);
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

        public void DeleteProcedureReference(int id)
        {
            ProcedureReference procedureReference = db.ProcedureReferences.Find(id);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.ProcedureReferences.Remove(procedureReference);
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

        public List<ProcedureReferenceViewModel> GetAllProcedureReferences()
        {
            try
            {
                return _mapper.Map<List<ProcedureReference>, List<ProcedureReferenceViewModel>>(db.ProcedureReferences.ToList());
            }
            catch (Exception)
            {
                throw;
            }
        }

        public ProcedureReference GetProcedureReference(int id)
        {
            throw new NotImplementedException();
        }

        public bool ProcedureReferenceExists(int id)
        {
            throw new NotImplementedException();
        }

        public void UpdateProcedureReference(ProcedureReferenceViewModel procedureReferenceModel)
        {
            ProcedureReference procedureReference = _mapper.Map<ProcedureReference>(procedureReferenceModel);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.Entry(procedureReference).State = EntityState.Modified;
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
