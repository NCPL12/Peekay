using System;
using System.Collections.Generic;

#nullable disable

namespace Gama_WebAPI.Models
{
    public partial class FilmTransaction
    {
        /// <summary>
        /// Constructor - initialize the transaction date to today for convenience
        /// </summary>
        public FilmTransaction()
        {
            this.Date = DateTime.Now;
        }
        public int ID { get; set; }
        public DateTime Date { get; set; }
        public int FoundryID { get; set; }
        public string ChallanNo { get; set; }
        public int DirectionID { get; set; }
        public float Area { get; set; }

        public virtual Direction Direction { get; set; }
        public virtual Foundry Foundry { get; set; }
    }
}
