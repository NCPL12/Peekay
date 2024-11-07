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
    public class SpecificationRepository : ISpecificationRepository
    {
        private RadiographyContext db = new RadiographyContext();
        private readonly IMapper _mapper;
        public SpecificationRepository(IMapper mapper)
        {
            _mapper = mapper;
        }

        public void AddSpecification(SpecificationViewModel specificationModel)
        {
            Specification specification = _mapper.Map<Specification>(specificationModel);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.Specifications.Add(specification);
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

        public void DeleteSpecification(int id)
        {
            Specification specification = db.Specifications.Find(id);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.Specifications.Remove(specification);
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

        public List<SpecificationViewModel> GetAllSpecifications()
        {
            try
            {
                return _mapper.Map<List<Specification>, List<SpecificationViewModel>>(db.Specifications.ToList());
            }
            catch (Exception)
            {
                throw;
            }
        }

        public SpecificationViewModel GetSpecification(int id)
        {
            throw new NotImplementedException();
        }

        public bool SpecificationExists(int id)
        {
            throw new NotImplementedException();
        }

        public void UpdateSpecification(SpecificationViewModel specificationModel)
        {
            Specification specification = _mapper.Map<Specification>(specificationModel);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.Entry(specification).State = EntityState.Modified;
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
