using System;
using System.Collections.Generic;

#nullable disable

namespace Gama_Model.ViewModel
{
    public partial class FilmTransactionViewModel
    {
        /// <summary>
        /// Constructor - initialize the transaction date to today for convenience
        /// </summary>
        public FilmTransactionViewModel()
        {
            this.Date = DateTime.Now;
        }
        public int ID { get; set; }
        public DateTime Date { get; set; }
        public int FoundryID { get; set; }
        public string ChallanNo { get; set; }
        public int DirectionID { get; set; }
        public float Area { get; set; }

        public string FoundryName { get; set; }
        public string DirectionName { get; set; }
    }
}
