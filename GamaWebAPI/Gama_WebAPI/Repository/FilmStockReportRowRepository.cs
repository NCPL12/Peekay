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
    public class FilmStockReportRowRepository : IFilmStockReportRowRepository
    {
        private RadiographyContext db = new RadiographyContext();
        private readonly IMapper _mapper;

        public FilmStockReportRowRepository(IMapper mapper)
        {
            _mapper = mapper;
        }
        public IEnumerable<FilmStockReportRowViewModel> GetAllFilmStockReportRows(int foundryId, DateTime fromDate, DateTime toDate)
        {
            var sentToHO = db.Directions.Single(p => p.Value == "SENT_TO_HO");

            var transactions = db.FilmTransactions.Where(p => p.FoundryID.Equals(foundryId))
                .Select(p => new
                {
                    Date = p.Date,
                    SentToHO = (float)(p.Direction.ID == sentToHO.ID ? p.Area : 0),
                    Consumed = (float)0,
                    ReceivedFromHO = (float)(p.Direction.ID == sentToHO.ID ? 0 : p.Area)
                });

            var consumptions = db.RGReportRows.Where(p => p.RGReport.FixedPattern.Customer.FoundryID.Equals(foundryId))
                                                            .Select(p => new
                                                            {
                                                                Date = p.RGReport.ReportDate,
                                                                SentToHO = (float)0,
                                                                Consumed = p.FilmSize.Area * p.FilmCount,
                                                                ReceivedFromHO = (float)0
                                                            });

            var all = transactions.Union(consumptions).ToList();

            var allByDate = from a in all
                            group a by a.Date.Date into g
                            select new
                            {
                                Date = g.Key,
                                SentToHO = g.Sum(p => p.SentToHO),
                                Consumed = g.Sum(p => p.Consumed),
                                ReceivedFromHO = g.Sum(p => p.ReceivedFromHO),
                            };

            var allByDateInSpan = allByDate.Where(p => p.Date >= fromDate && p.Date <= toDate);

            var openingStockonFromDate = allByDate.Where(p => p.Date < fromDate).Sum(p => p.ReceivedFromHO - p.SentToHO - p.Consumed);

            var stock = (from r in allByDateInSpan
                             //opening stock for each date, since openingStockonFromDate is calculated at one shot, remaining should be fast enough
                         let openingStock = openingStockonFromDate + allByDateInSpan
                                                                     .Where(p => p.Date < r.Date)
                                                                     .Sum(p => p.ReceivedFromHO - p.SentToHO - p.Consumed)
                         select new FilmStockReportRowViewModel
                         {
                             ID = Guid.NewGuid(), //just to ensure rows are unique
                             Date = r.Date,
                             OpeningStock = openingStock,
                             SentToHO = r.SentToHO,
                             Consumed = r.Consumed,
                             ReceivedFromHO = r.ReceivedFromHO,
                             ClosingStock = openingStock + r.ReceivedFromHO - r.SentToHO - r.Consumed
                         }).OrderBy(p => p.Date);

            return stock;
        }
    }
}
