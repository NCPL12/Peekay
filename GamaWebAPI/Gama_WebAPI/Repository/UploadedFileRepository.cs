using AutoMapper;
using Gama_Model.ViewModel;
using Gama_WebAPI.Models;
using Gama_WebAPI.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Repository
{
    public class UploadedFileRepository : IUploadedFileRepository
    {
        private RadiographyContext db = new RadiographyContext();
        private readonly IMapper _mapper;

        public UploadedFileRepository(IMapper mapper)
        {
            _mapper = mapper;
        }

        public int AddUploadedFile(UploadedFileViewModel uploadedFileModel)
        {
            UploadedFile uploadedFile = _mapper.Map<UploadedFile>(uploadedFileModel);
            int uploadFileID = 0;
            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.UploadedFiles.Add(uploadedFile);
                    db.SaveChanges();

                    dbContextTransaction.Commit();

                    uploadFileID = uploadedFile.ID;
                }
                catch (Exception ex)
                {
                    dbContextTransaction.Rollback();
                    throw;
                }
            }

            return uploadFileID;
        }

        public void DeleteUploadedFile(int id)
        {
            UploadedFile uploadedFile = db.UploadedFiles.Find(id);

            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.UploadedFiles.Remove(uploadedFile);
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

        public List<UploadedFileViewModel> GetAllUploadedFiles()
        {
            throw new NotImplementedException();
        }

        public UploadedFileViewModel GetUploadedFile(int id)
        {
            throw new NotImplementedException();
        }

        public void UpdateUploadedFile(UploadedFileViewModel uploadedFileModel)
        {
            throw new NotImplementedException();
        }

        public bool UploadedFileExists(int id)
        {
            throw new NotImplementedException();
        }
    }
}
