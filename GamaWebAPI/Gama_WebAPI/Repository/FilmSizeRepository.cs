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
    public class FilmSizeRepository : IFilmSizeRepository
    {
        private RadiographyContext db = new RadiographyContext();
        private readonly IMapper _mapper;
        public FilmSizeRepository(IMapper mapper)
        {
            _mapper = mapper;
        }
        public void AddFilmSize(FilmSizeViewModel filmSizeModel)
        {
            FilmSize filmSize = _mapper.Map<FilmSize>(filmSizeModel);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.FilmSizes.Add(filmSize);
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

        public void DeleteFilmSize(int id)
        {
            FilmSize filmSize = db.FilmSizes.Find(id);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.FilmSizes.Remove(filmSize);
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

        public bool FilmSizeExists(int id)
        {
            throw new NotImplementedException();
        }

        public List<FilmSizeViewModel> GetAllFilmSizes()
        {
            try
            {
                return _mapper.Map<List<FilmSize>, List<FilmSizeViewModel>>(db.FilmSizes.ToList());
            }
            catch (Exception)
            {
                throw;
            }
        }

        public FilmSizeViewModel GetFilmSize(int id)
        {
            throw new NotImplementedException();
        }

        public void UpdateFilmSize(FilmSizeViewModel filmSizeModel)
        {
            FilmSize filmSize = _mapper.Map<FilmSize>(filmSizeModel);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.Entry(filmSize).State = EntityState.Modified;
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
