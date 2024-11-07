using Gama_WebAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Repository.Interface
{
    public interface ISegmentClassRepository
    {
        List<SegmentClass> GetAllSegmentClasses();
        SegmentClass GetSegmentClass(int id);
    }
}
