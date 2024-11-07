using Gama_Model.ViewModel;
using Gama_WebAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Repository.Interface
{
    public interface IFilmTransactionRepository
    {
        List<FilmTransactionViewModel> GetAllFilmTransactions();
        List<FilmTransactionViewModel> GetAllFilmTransactions(DateTime fromDate, DateTime toDate, Guid userId);
        FilmTransactionViewModel GetFilmTransaction(int id);
        void UpdateFilmTransaction(FilmTransactionViewModel filmTransactionModel);
        void AddFilmTransaction(FilmTransactionViewModel filmTransactionModel);
        void DeleteFilmTransaction(int id);
        bool FilmTransactionExists(int id);
    }
}
