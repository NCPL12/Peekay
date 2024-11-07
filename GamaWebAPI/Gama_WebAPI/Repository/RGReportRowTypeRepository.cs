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
    public class RGReportRowTypeRepository : IRGReportRowTypeRepository
    {
        private RadiographyContext db = new RadiographyContext();
        private readonly IMapper _mapper;
        public RGReportRowTypeRepository(IMapper mapper)
        {
            _mapper = mapper;
        }

        public void AddRGReportRowType(RGReportRowTypeViewModel rgReportRowTypeModel)
        {
            throw new NotImplementedException();
        }

        public void DeleteRGReportRowType(int id)
        {
            throw new NotImplementedException();
        }

        public List<RGReportRowTypeViewModel> GetAllRGReportRowTypes()
        {
            try
            {
                return _mapper.Map<List<RGReportRowType>, List<RGReportRowTypeViewModel>>(db.RGReportRowTypes.ToList());
            }
            catch (Exception)
            {
                throw;
            }
        }

        public RGReportRowTypeViewModel GetRGReportRowType(int id)
        {
            throw new NotImplementedException();
        }

        public bool RGReportRowTypeExists(int id)
        {
            throw new NotImplementedException();
        }

        public void UpdateRGReportRowType(int id, RGReportRowTypeViewModel rgReportRowTypeModel)
        {
            throw new NotImplementedException();
        }
    }
}
