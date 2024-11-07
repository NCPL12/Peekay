using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

#nullable disable

namespace Gama_WebAPI.Models
{
    /// <summary>
    /// This class represents a single Radiography report entry, which forms the basis of all the work done 
    /// by the users of this software
    /// </summary>
    public partial class RGReport
    {
        public RGReport()
        {
            RGReportRows = new HashSet<RGReportRow>();
        }

        public int ID { get; set; }
        public int FixedPatternID { get; set; }
        public int CoverageID { get; set; }
        public string LeadScreen { get; set; }
        public string Source { get; set; }
        public string RTNo { get; set; }
        public string ReportNo { get; set; }
        public string HeatNo { get; set; }
        public string ProcedureRef { get; set; }
        public string Specifications { get; set; }
        public DateTime ReportDate { get; set; }
        public string Film { get; set; }
        public DateTime DateOfTest { get; set; }
        public int? ShiftID { get; set; }
        public string EvaluationAsPer { get; set; }
        public string AcceptanceAsPer { get; set; }
        public string DrawingNo { get; set; }
        public int StatusID { get; set; }
        public string Result { get; set; }
        public bool First { get; set; }
        public bool RowsDeleted { get; set; }
        public string EndCustomerName { get; set; }
        public string ReportType { get; set; }
        public int ReshootNo { get; set; }
        public string ReportTypeAndNo { get; set; }
        public string Strength { get; set; }
        public string SourceSize { get; set; }
        public string Viewing { get; set; }
        public string LeadScreenBack { get; set; }

        public virtual Coverage Coverage { get; set; }
        public virtual FixedPattern FixedPattern { get; set; }
        public virtual Shift Shift { get; set; }
        public virtual RGStatus Status { get; set; }

        private ICollection<RGReportRow> rgReportRows;
        public ICollection<RGReportRow> RGReportRows
        {
            get
            {
                if (rgReportRows == null)
                    rgReportRows = new List<RGReportRow>(); // just needed to initialize the value not just return a new List        
                return rgReportRows;
            }
            set
            { rgReportRows = value; }
        }


        /// <summary>
        /// Calculated field that gets the energy area for this particular report
        /// </summary>
        [NotMapped]        
        public Dictionary<String, float> EnergyAreas
        {
            get
            {
                if (RGReportRows == null)
                    return null;

                var summary = from r in RGReportRows
                              where r.RemarkText != "RETAKE" //Roopesh: 30-Jun-2012
                              group r by r.EnergyText into g
                              select new
                              {
                                  Energy = g.Key,
                                  Area = g.Sum(p => p.FilmArea)
                              }; //TODO: note this exact logic is present in FinalRTReport as well. Whenever making changes here make there too. 

                return summary.ToDictionary(s => s.Energy, s => s.Area);
            }
        }

        [NotMapped]        
        public Dictionary<String, float> ExposedEnergyAreas
        {
            get
            {
                if (RGReportRows == null)
                    return null;

                var summary = from r in RGReportRows
                              group r by r.EnergyText into g
                              select new
                              {
                                  Energy = g.Key,
                                  Area = g.Sum(p => p.FilmArea)
                              }; //TODO: note this exact logic is present in FinalRTReport as well. Whenever making changes here make there too. 

                return summary.ToDictionary(s => s.Energy, s => s.Area);
            }
        }

        [NotMapped]        
        public Dictionary<String, float> RetakeEnergyAreas
        {
            get
            {
                if (RGReportRows == null)
                    return null;

                var summary = from r in RGReportRows
                              where r.RemarkText == "RETAKE"
                              group r by r.EnergyText into g
                              select new
                              {
                                  Energy = g.Key,
                                  Area = g.Sum(p => p.FilmArea)
                              }; //TODO: note this exact logic is present in FinalRTReport as well. Whenever making changes here make there too. 

                return summary.ToDictionary(s => s.Energy, s => s.Area);
            }
        }


        [NotMapped]        
        public string TotalArea
        {
            get
            {
                return this.RGReportRows == null ? "0" :
                    this.RGReportRows
                    .Where(p => p.RemarkText != "RETAKE")
                    .Sum(p => p.FilmArea)
                    .ToString();
            }
        }


        [NotMapped]        
        public string TotalFilmCount
        {
            get
            {
                return this.RGReportRows == null ? "0" :
                    this.RGReportRows
                    .Sum(p => p.FilmCount)
                    .ToString();
            }
        }

        [NotMapped]        
        public string ExposedTotalArea
        {
            get
            {
                return RGReportRows == null
                           ? "0"
                           : RGReportRows
                                 .Sum(p => p.FilmArea)
                                 .ToString();
            }
        }

        [NotMapped]        
        public string RetakeTotalArea
        {
            get
            {
                return RGReportRows == null
                           ? "0"
                           : RGReportRows
                                 .Where(p => p.RemarkText == "RETAKE")
                                 .Sum(p => p.FilmArea)
                                 .ToString();
            }
        }

        [NotMapped]
        public bool CanDelete
        {
            get
            {
                using (var ctx = new RadiographyContext())
                {
                    //check if there is an report for this RTNo newer that this report, if so can't delete
                    var newerReportCount = ctx.RGReports.Count(p => p.RTNo == this.RTNo &&
                                                                    p.ReportNo != this.ReportNo &&
                                                                    p.ReportDate > this.ReportDate);

                    return newerReportCount == 0;
                }
            }
        }

        public byte[] getCompanyLogo()
        {
            using (var ctx = new RadiographyContext())
            {
                //var company = ctx.Companies.Include(p => p.Logo).First();
                //if (company.Logo != null)
               // {
               //     return company.Logo.FileData;
               // }
            }
            return null;
        }

        [NotMapped]
        public String TotalAreaInCms
        {
            get
            {
                return this.RGReportRows == null ? "0" :
                    this.RGReportRows
                    .Where(p => p.RemarkText != "RETAKE")
                    .Sum(p => p.FilmAreaInCms)
                    .ToString();
            }
        }

        /// <summary>
        /// Calculated field that gets the energy area for this particular report
        /// </summary>
        [NotMapped]        
        public Dictionary<String, float> EnergyAreasInCms
        {
            get
            {
                if (RGReportRows == null)
                    return null;

                var summary = from r in RGReportRows
                              where r.RemarkText != "RETAKE" //Roopesh: 30-Jun-2012
                              group r by r.EnergyText into g
                              select new
                              {
                                  Energy = g.Key,
                                  Area = g.Sum(p => p.FilmAreaInCms)
                              }; //TODO: note this exact logic is present in FinalRTReport as well. Whenever making changes here make there too. 

                return summary.ToDictionary(s => s.Energy, s => s.Area);
            }
        }

        [NotMapped]        
        public Dictionary<String, float> ExposedEnergyAreasInCms
        {
            get
            {
                if (RGReportRows == null)
                    return null;

                var summary = from r in RGReportRows
                              group r by r.EnergyText into g
                              select new
                              {
                                  Energy = g.Key,
                                  Area = g.Sum(p => p.FilmAreaInCms)
                              }; //TODO: note this exact logic is present in FinalRTReport as well. Whenever making changes here make there too. 

                return summary.ToDictionary(s => s.Energy, s => s.Area);
            }
        }

        [NotMapped]        
        public Dictionary<String, float> RetakeEnergyAreasInCms
        {
            get
            {
                if (RGReportRows == null)
                    return null;

                var summary = from r in RGReportRows
                              where r.RemarkText == "RETAKE"
                              group r by r.EnergyText into g
                              select new
                              {
                                  Energy = g.Key,
                                  Area = g.Sum(p => p.FilmAreaInCms)
                              }; //TODO: note this exact logic is present in FinalRTReport as well. Whenever making changes here make there too. 

                return summary.ToDictionary(s => s.Energy, s => s.Area);
            }
        }

        [NotMapped]        
        public string ExposedTotalAreaInCms
        {
            get
            {
                return RGReportRows == null
                           ? "0"
                           : RGReportRows
                                 .Sum(p => p.FilmAreaInCms)
                                 .ToString();
            }
        }

        [NotMapped]        
        public string RetakeTotalAreaInCms
        {
            get
            {
                return RGReportRows == null
                           ? "0"
                           : RGReportRows
                                 .Where(p => p.RemarkText == "RETAKE")
                                 .Sum(p => p.FilmAreaInCms)
                                 .ToString();
            }
        }

        ///////////////////////

        /// <summary>
        /// Calculated field that gets the energy area for this particular report
        /// </summary>
        [NotMapped]        
        public Dictionary<String, float> EnergyAreasForFirstFilm
        {
            get
            {
                if (RGReportRows == null)
                    return null;

                var summary = from r in RGReportRows
                              where r.RemarkText != "RETAKE" //Roopesh: 30-Jun-2012
                              group r by r.EnergyText into g
                              select new
                              {
                                  Energy = g.Key,
                                  Area = g.Sum(p => p.FilmAreaFirstFilm)
                              }; //TODO: note this exact logic is present in RGReport as well. Whenever making changes here make there too. 

                return summary.ToDictionary(s => s.Energy, s => s.Area);
            }
        }

        /// <summary>
        /// Calculated field that gets the energy area for this particular report
        /// </summary>
        [NotMapped]       
        public Dictionary<String, float> EnergyAreasForAdditionalFilm
        {
            get
            {
                if (RGReportRows == null)
                    return null;

                var summary = from r in RGReportRows
                              where r.RemarkText != "RETAKE" //Roopesh: 30-Jun-2012
                              group r by r.EnergyText into g
                              select new
                              {
                                  Energy = g.Key,
                                  Area = g.Sum(p => p.FilmAreaAdditionalFilm)
                              }; //TODO: note this exact logic is present in RGReport as well. Whenever making changes here make there too. 

                return summary.ToDictionary(s => s.Energy, s => s.Area);
            }
        }

        /// <summary>
        /// Calculated field that gets the energy area for this particular report
        /// </summary>
        [NotMapped]        
        public Dictionary<String, float> EnergyAreasInCmsForFirstFilm
        {
            get
            {
                if (RGReportRows == null)
                    return null;

                var summary = from r in RGReportRows
                              where r.RemarkText != "RETAKE" //Roopesh: 30-Jun-2012
                              group r by r.EnergyText into g
                              select new
                              {
                                  Energy = g.Key,
                                  Area = g.Sum(p => p.FilmAreaInCmsFirstFilm)
                              }; //TODO: note this exact logic is present in RGReport as well. Whenever making changes here make there too. 

                return summary.ToDictionary(s => s.Energy, s => s.Area);
            }
        }

        /// <summary>
        /// Calculated field that gets the energy area for this particular report
        /// </summary>
        [NotMapped]        
        public Dictionary<String, float> EnergyAreasInCmsForAdditionalFilm
        {
            get
            {
                if (RGReportRows == null)
                    return null;

                var summary = from r in RGReportRows
                              where r.RemarkText != "RETAKE" //Roopesh: 30-Jun-2012
                              group r by r.EnergyText into g
                              select new
                              {
                                  Energy = g.Key,
                                  Area = g.Sum(p => p.FilmAreaInCmsAdditionalFilm)
                              }; //TODO: note this exact logic is present in RGReport as well. Whenever making changes here make there too. 

                return summary.ToDictionary(s => s.Energy, s => s.Area);
            }
        }

        [NotMapped]        
        public Dictionary<String, float> ExposedEnergyAreasForFirstFilm
        {
            get
            {
                if (RGReportRows == null)
                    return null;

                var summary = from r in RGReportRows
                              group r by r.EnergyText into g
                              select new
                              {
                                  Energy = g.Key,
                                  Area = g.Sum(p => p.FilmAreaFirstFilm)
                              };

                return summary.ToDictionary(s => s.Energy, s => s.Area);
            }
        }

        [NotMapped]        
        public Dictionary<String, float> ExposedEnergyAreasForAdditionalFilm
        {
            get
            {
                if (RGReportRows == null)
                    return null;

                var summary = from r in RGReportRows
                              group r by r.EnergyText into g
                              select new
                              {
                                  Energy = g.Key,
                                  Area = g.Sum(p => p.FilmAreaAdditionalFilm)
                              };

                return summary.ToDictionary(s => s.Energy, s => s.Area);
            }
        }

        [NotMapped]        
        public Dictionary<String, float> ExposedEnergyAreasInCmsForFirstFilm
        {
            get
            {
                if (RGReportRows == null)
                    return null;

                var summary = from r in RGReportRows
                              group r by r.EnergyText into g
                              select new
                              {
                                  Energy = g.Key,
                                  Area = g.Sum(p => p.FilmAreaInCmsFirstFilm)
                              };

                return summary.ToDictionary(s => s.Energy, s => s.Area);
            }
        }

        [NotMapped]        
        public Dictionary<String, float> ExposedEnergyAreasInCmsForAdditionalFilm
        {
            get
            {
                if (RGReportRows == null)
                    return null;

                var summary = from r in RGReportRows
                              group r by r.EnergyText into g
                              select new
                              {
                                  Energy = g.Key,
                                  Area = g.Sum(p => p.FilmAreaInCmsAdditionalFilm)
                              };

                return summary.ToDictionary(s => s.Energy, s => s.Area);
            }
        }

        [NotMapped]        
        public Dictionary<String, float> RetakeEnergyAreasForFirstFilm
        {
            get
            {
                if (RGReportRows == null)
                    return null;

                var summary = from r in RGReportRows
                              where r.RemarkText == "RETAKE"
                              group r by r.EnergyText into g
                              select new
                              {
                                  Energy = g.Key,
                                  Area = g.Sum(p => p.FilmAreaFirstFilm)
                              };

                return summary.ToDictionary(s => s.Energy, s => s.Area);
            }
        }

        [NotMapped]        
        public Dictionary<String, float> RetakeEnergyAreasForAdditionalFilm
        {
            get
            {
                if (RGReportRows == null)
                    return null;

                var summary = from r in RGReportRows
                              where r.RemarkText == "RETAKE"
                              group r by r.EnergyText into g
                              select new
                              {
                                  Energy = g.Key,
                                  Area = g.Sum(p => p.FilmAreaAdditionalFilm)
                              };

                return summary.ToDictionary(s => s.Energy, s => s.Area);
            }
        }

        [NotMapped]        
        public Dictionary<String, float> RetakeEnergyAreasInCmsForFirstFilm
        {
            get
            {
                if (RGReportRows == null)
                    return null;

                var summary = from r in RGReportRows
                              where r.RemarkText == "RETAKE"
                              group r by r.EnergyText into g
                              select new
                              {
                                  Energy = g.Key,
                                  Area = g.Sum(p => p.FilmAreaInCmsFirstFilm)
                              };

                return summary.ToDictionary(s => s.Energy, s => s.Area);
            }
        }

        [NotMapped]       
        public Dictionary<String, float> RetakeEnergyAreasInCmsForAdditionalFilm
        {
            get
            {
                if (RGReportRows == null)
                    return null;

                var summary = from r in RGReportRows
                              where r.RemarkText == "RETAKE"
                              group r by r.EnergyText into g
                              select new
                              {
                                  Energy = g.Key,
                                  Area = g.Sum(p => p.FilmAreaInCmsAdditionalFilm)
                              };

                return summary.ToDictionary(s => s.Energy, s => s.Area);
            }
        }
    }
}
