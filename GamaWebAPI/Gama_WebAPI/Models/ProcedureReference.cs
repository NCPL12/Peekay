using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable

namespace Gama_WebAPI.Models
{
    public partial class ProcedureReference
    {
        public int ID { get; set; }
        public string Value { get; set; }
        public static ProcedureReference getProcedureReference(string procedureReference, RadiographyContext ctx)
        {
            return ctx.ProcedureReferences.FirstOrDefault(p => p.Value.ToUpper() == procedureReference.ToUpper());
        }
    }
}
