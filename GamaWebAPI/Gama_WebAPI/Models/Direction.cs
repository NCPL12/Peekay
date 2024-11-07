using System;
using System.Collections.Generic;

#nullable disable

namespace Gama_WebAPI.Models
{
    public partial class Direction
    {
        public Direction()
        {
            FilmTransactions = new HashSet<FilmTransaction>();
        }

        public int ID { get; set; }
        public string Value { get; set; }

        public virtual ICollection<FilmTransaction> FilmTransactions { get; set; }
    }
}
