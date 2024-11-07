using Gama_Model.ViewModel;
using Gama_WebAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Repository.Interface
{
    public interface IFilmSizeRepository
    {
        List<FilmSizeViewModel> GetAllFilmSizes();
        FilmSizeViewModel GetFilmSize(int id);
        void UpdateFilmSize(FilmSizeViewModel filmSizeModel);
        void AddFilmSize(FilmSizeViewModel filmSizeModel);
        void DeleteFilmSize(int id);
        bool FilmSizeExists(int id);        
    }
}
