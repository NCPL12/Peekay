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
    public class FilmTransactionRepository : IFilmTransactionRepository
    {
        private RadiographyContext db = new RadiographyContext();
        private readonly IMapper _mapper;

        public FilmTransactionRepository(IMapper mapper)
        {
            _mapper = mapper;
        }
        public void AddFilmTransaction(FilmTransactionViewModel filmTransactionModel)
        {
            FilmTransaction filmTransaction = _mapper.Map<FilmTransaction>(filmTransactionModel);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.FilmTransactions.Add(filmTransaction);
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

        public void DeleteFilmTransaction(int id)
        {
            FilmTransaction filmTransaction = db.FilmTransactions.Find(id);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.FilmTransactions.Remove(filmTransaction);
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

        public bool FilmTransactionExists(int id)
        {
            throw new NotImplementedException();
        }

        public List<FilmTransactionViewModel> GetAllFilmTransactions()
        {
            try
            {
                return _mapper.Map<List<FilmTransaction>, List<FilmTransactionViewModel>>(db.FilmTransactions.ToList());
            }
            catch (Exception)
            {
                throw;
            }
        }

        public FilmTransactionViewModel GetFilmTransaction(int id)
        {
            try
            {
                FilmTransaction filmTransaction = db.FilmTransactions.Find(id);
                FilmTransactionViewModel foundryViewModel = _mapper.Map<FilmTransactionViewModel>(filmTransaction);
                return foundryViewModel;
            }
            catch (Exception)
            {

                throw;
            }
        }

        public void UpdateFilmTransaction(FilmTransactionViewModel filmTransactionModel)
        {
            FilmTransaction filmTransaction = _mapper.Map<FilmTransaction>(filmTransactionModel);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.Entry(filmTransaction).State = EntityState.Modified;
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

        public List<FilmTransactionViewModel> GetAllFilmTransactions(DateTime fromDate, DateTime toDate,Guid userId)
        {
            fromDate = fromDate.Date;
            toDate = toDate.Date.AddDays(1);
            List<FilmTransactionViewModel> filmTransactions = new List<FilmTransactionViewModel>();

            #region # Get foundry ID for logged In user
            UserManagerRepository userManagerRepository = new UserManagerRepository(_mapper);
            UserViewModel user = userManagerRepository.GetUser(userId);
            var foundryID = userManagerRepository.GetFoundryIDForUser(user);
            #endregion

            try
            {

                foreach (FilmTransaction filmTransaction in db.FilmTransactions.Where(p =>
                                                                p.Date >= fromDate &&
                                                                    p.Date <= toDate &&
                                                                    p.Foundry.ID == (foundryID ?? p.Foundry.ID)).Include(f => f.Foundry).Include(d => d.Direction)
                                                         .OrderBy(p => p.Date).ToList())
                {
                    FilmTransactionViewModel filmTransactionViewModel = _mapper.Map<FilmTransactionViewModel>(filmTransaction);
                    filmTransactionViewModel.FoundryName = filmTransaction.Foundry.FoundryName;
                    filmTransactionViewModel.DirectionName = filmTransaction.Direction.Value;
                    filmTransactions.Add(filmTransactionViewModel);
                }
                return filmTransactions;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
