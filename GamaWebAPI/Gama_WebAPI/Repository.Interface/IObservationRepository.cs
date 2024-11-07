using Gama_Model.ViewModel;
using Gama_WebAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Repository.Interface
{
    public interface IObservationRepository
    {
        List<ObservationViewModel> GetAllObservations();
        ObservationViewModel GetObservation(int id);
        void UpdateObservation(ObservationViewModel observationModel);
        void AddObservation(ObservationViewModel observationModel);
        void DeleteObservation(int id);
        bool ObservationExists(int id);
    }
}
