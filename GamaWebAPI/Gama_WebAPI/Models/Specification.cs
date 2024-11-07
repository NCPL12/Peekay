using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable

namespace Gama_WebAPI.Models
{
    public partial class Specification
    {
        public int ID { get; set; }
        public string Value { get; set; }

        public static Specification getSpecification(string specification, RadiographyContext ctx)
        {
            return ctx.Specifications.FirstOrDefault(p => p.Value.ToUpper() == specification.ToUpper());
        }
    }
}
