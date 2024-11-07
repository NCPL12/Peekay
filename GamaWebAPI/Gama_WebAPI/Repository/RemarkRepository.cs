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
    public class RemarkRepository : IRemarkRepository
    {
        private RadiographyContext db = new RadiographyContext();
        private readonly IMapper _mapper;
        public RemarkRepository(IMapper mapper)
        {
            _mapper = mapper;
        }

        public void AddRemark(RemarkViewModel remarkModel)
        {
            throw new NotImplementedException();
        }

        public void DeleteRemark(int id)
        {
            throw new NotImplementedException();
        }

        public List<RemarkViewModel> GetAllRemarks()
        {
            try
            {
                return _mapper.Map<List<Remark>, List<RemarkViewModel>>(db.Remarks.ToList());
            }
            catch (Exception)
            {
                throw;
            }
        }

        public RemarkViewModel GetRemark(int id)
        {
            throw new NotImplementedException();
        }

        public bool RemarkExists(int id)
        {
            throw new NotImplementedException();
        }

        public void UpdateRemark(int id, RemarkViewModel remarkModel)
        {
            throw new NotImplementedException();
        }
    }
}
