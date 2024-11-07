using Gama_Model.ViewModel;
using Gama_WebAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Repository.Interface
{
    public interface IUploadedFileRepository
    {
        List<UploadedFileViewModel> GetAllUploadedFiles();
        UploadedFileViewModel GetUploadedFile(int id);
        void UpdateUploadedFile(UploadedFileViewModel uploadedFileModel);
        int AddUploadedFile(UploadedFileViewModel uploadedFileModel);
        void DeleteUploadedFile(int id);
        bool UploadedFileExists(int id);
    }
}
