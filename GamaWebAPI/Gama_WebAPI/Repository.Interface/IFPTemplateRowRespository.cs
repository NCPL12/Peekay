using Gama_WebAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gama_WebAPI.Repository.Interface
{
    public interface IFPTemplateRowRespository
    {
        List<FPTemplateRow> GetAllFPTemplateRows();
        FPTemplateRow GetFPTemplateRow(int id);
        void UpdateFPTemplateRow(int id, FPTemplateRow fpTemplateRowModel);
        void AddFPTemplateRow(FPTemplateRow fpTemplateRowModel);
        void DeleteFPTemplateRow(int id);
        bool FPTemplateRowExists(int id);
    }
}
