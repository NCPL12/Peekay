using Gama_Utilities.Utility;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.IO;
using System.Linq;
#nullable disable

namespace Gama_Model.ViewModel
{
    public partial class FinalRTReportViewModel
    {
        public int ID { get; set; }
        public int FixedPatternID { get; set; }
        public int ShiftID { get; set; }
        public int StatusID { get; set; }
        public int CoverageID { get; set; }

        public CoverageViewModel Coverage { get; set; }
        public FixedPatternViewModel FixedPattern { get; set; }
        public ShiftViewModel Shift { get; set; }
        public RGStatusViewModel Status { get; set; }



        public string LeadScreen { get; set; }

        public string LeadScreenBack { get; set; }

        public string Strength { get; set; }

        public string Source { get; set; }

        public string SourceSize { get; set; }

        public string RTNo { get; set; }

        public string ReportNo { get; set; }

        public string HeatNo { get; set; }

        public string ProcedureRef { get; set; }

        public string Specifications { get; set; }

        public string ReportDate { get; set; }

        public string Film { get; set; }

        public string DateOfTest { get; set; }


        public string EndCustomerName { get; set; }

        private string evaluationAsPer;

        public string EvaluationAsPer
        {
            get
            {

                if (FinalRTReportRows == null)
                    return string.Empty;
                else
                {
                    try
                    {
                        int range1 = 0, range2 = 0, range3 = 0;

                        foreach (var row in FinalRTReportRows)
                        {
                            //var thicknessValue = Convert.ToInt32(row.ThicknessRange.Split('-').ToList().Select(k => int.Parse(k.Trim())).Average());
                            var thicknessValue = row.ThicknessRange.Contains("-") ? Convert.ToInt32(row.ThicknessRange.Split('-').ToList().Select(k => int.Parse(k.Trim())).Max()) : Convert.ToInt32(row.ThicknessRange);
                            if (thicknessValue >= 0 && thicknessValue <= 50)
                                range1++;
                            if (thicknessValue >= 51 && thicknessValue <= 114)
                                range2++;
                            if (thicknessValue >= 115 && thicknessValue <= 305)
                                range3++;
                        }

                        var eval = "ASTM";
                        if (range1 > 0)
                            eval = eval + " E446";
                        if (range2 > 0)
                            eval = eval == "ASTM" ? eval + " E186" : eval + " / E186 ";
                        if (range3 > 0)
                            eval = eval == "ASTM" ? eval + " E280" : eval + " / E280 ";

                        return eval == "ASTM" ? string.Empty : eval;
                    }
                    catch
                    {
                        return string.Empty;
                    }
                }
            }
            set { evaluationAsPer = value; }

        }

        public string AcceptanceAsPer { get; set; }

        public string DrawingNo { get; set; }



        public string Viewing { get; set; }


        public ICollection<FinalRTReportRowViewModel> FinalRTReportRows { get; set; }


        public string Result { get; set; }


        public string ReportTypeNo { get; set; }


        public string TotalArea
        {
            get
            {
                if (this.FinalRTReportRows == null)
                    return "0";

                return this.FinalRTReportRows
                    .Where(p => p.RemarkText != "RETAKE")
                    .Sum(p => p.FilmArea).ToString();
            }
        }


        public string TotalFilmCount
        {
            get
            {
                return FinalRTReportRows == null
                           ? "0"
                           : FinalRTReportRows
                                 .Sum(p => p.FilmCount)
                                 .ToString();
            }
        }


        public string ExposedTotalArea
        {
            get
            {
                return FinalRTReportRows == null
                           ? "0"
                           : FinalRTReportRows
                                 .Sum(p => p.FilmArea)
                                 .ToString();
            }
        }


        public string RetakeTotalArea
        {
            get
            {
                return FinalRTReportRows == null
                           ? "0"
                           : FinalRTReportRows
                                 .Where(p => p.RemarkText == "RETAKE")
                                 .Sum(p => p.FilmArea)
                                 .ToString();
            }
        }


        /// <summary>
        /// Calculated field that gets the energy area for this particular report
        /// </summary>

        public Dictionary<string, float> EnergyAreas
        {
            get
            {
                if (FinalRTReportRows == null)
                    return null;

                var summary = from r in FinalRTReportRows
                              where r.RemarkText != "RETAKE" //Roopesh: 30-Jun-2012
                              group r by r.Energy.Name into g
                              select new
                              {
                                  Energy = g.Key,
                                  Area = g.Sum(p => p.FilmArea)
                              }; //TODO: note this exact logic is present in RGReport as well. Whenever making changes here make there too. 

                return summary.ToDictionary(s => s.Energy, s => s.Area);
            }
        }


        public Dictionary<string, float> ExposedEnergyAreas
        {
            get
            {
                if (FinalRTReportRows == null)
                    return null;

                var summary = from r in FinalRTReportRows
                              group r by r.Energy.Name into g
                              select new
                              {
                                  Energy = g.Key,
                                  Area = g.Sum(p => p.FilmArea)
                              };

                return summary.ToDictionary(s => s.Energy, s => s.Area);
            }
        }


        public Dictionary<string, float> RetakeEnergyAreas
        {
            get
            {
                if (FinalRTReportRows == null)
                    return null;

                var summary = from r in FinalRTReportRows
                              where r.RemarkText == "RETAKE"
                              group r by r.Energy.Name into g
                              select new
                              {
                                  Energy = g.Key,
                                  Area = g.Sum(p => p.FilmArea)
                              };

                return summary.ToDictionary(s => s.Energy, s => s.Area);
            }
        }


        public byte[] GetCompanyLogo()
        {
            return null;
        }

        public byte[] GetCustomerLogo()
        {

            return null;
        }


        public string TotalAreaInCms
        {
            get
            {
                if (this.FinalRTReportRows == null)
                    return "0";

                return this.FinalRTReportRows
                    .Where(p => p.RemarkText != "RETAKE")
                    .Sum(p => p.FilmAreaInCms).ToString();
            }
        }


        public string ExposedTotalAreaInCms
        {
            get
            {
                return FinalRTReportRows == null
                           ? "0"
                           : FinalRTReportRows
                                 .Sum(p => p.FilmAreaInCms)
                                 .ToString();
            }
        }


        public string RetakeTotalAreaInCms
        {
            get
            {
                return FinalRTReportRows == null
                           ? "0"
                           : FinalRTReportRows
                                 .Where(p => p.RemarkText == "RETAKE")
                                 .Sum(p => p.FilmAreaInCms)
                                 .ToString();
            }
        }

        /// <summary>
        /// Calculated field that gets the energy area for this particular report
        /// </summary>

        public Dictionary<string, float> EnergyAreasInCms
        {
            get
            {
                if (FinalRTReportRows == null)
                    return null;

                var summary = from r in FinalRTReportRows
                              where r.RemarkText != "RETAKE" //Roopesh: 30-Jun-2012
                              group r by r.Energy.Name into g
                              select new
                              {
                                  Energy = g.Key,
                                  Area = g.Sum(p => p.FilmAreaInCms)
                              }; //TODO: note this exact logic is present in RGReport as well. Whenever making changes here make there too. 

                return summary.ToDictionary(s => s.Energy, s => s.Area);
            }
        }


        public Dictionary<string, float> ExposedEnergyAreasInCms
        {
            get
            {
                if (FinalRTReportRows == null)
                    return null;

                var summary = from r in FinalRTReportRows
                              group r by r.Energy.Name into g
                              select new
                              {
                                  Energy = g.Key,
                                  Area = g.Sum(p => p.FilmAreaInCms)
                              };

                return summary.ToDictionary(s => s.Energy, s => s.Area);
            }
        }


        public Dictionary<string, float> RetakeEnergyAreasInCms
        {
            get
            {
                if (FinalRTReportRows == null)
                    return null;

                var summary = from r in FinalRTReportRows
                              where r.RemarkText == "RETAKE"
                              group r by r.Energy.Name into g
                              select new
                              {
                                  Energy = g.Key,
                                  Area = g.Sum(p => p.FilmAreaInCms)
                              };

                return summary.ToDictionary(s => s.Energy, s => s.Area);
            }
        }

        ///////////////////////

        /// <summary>
        /// Calculated field that gets the energy area for this particular report
        /// </summary>

        public Dictionary<string, float> EnergyAreasForFirstFilm
        {
            get
            {
                if (FinalRTReportRows == null)
                    return null;

                var summary = from r in FinalRTReportRows
                              where r.RemarkText != "RETAKE" //Roopesh: 30-Jun-2012
                              group r by r.Energy.Name into g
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

        public Dictionary<string, float> EnergyAreasForAdditionalFilm
        {
            get
            {
                if (FinalRTReportRows == null)
                    return null;

                var summary = from r in FinalRTReportRows
                              where r.RemarkText != "RETAKE" //Roopesh: 30-Jun-2012
                              group r by r.Energy.Name into g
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

        public Dictionary<string, float> EnergyAreasInCmsForFirstFilm
        {
            get
            {
                if (FinalRTReportRows == null)
                    return null;

                var summary = from r in FinalRTReportRows
                              where r.RemarkText != "RETAKE" //Roopesh: 30-Jun-2012
                              group r by r.Energy.Name into g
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

        public Dictionary<string, float> EnergyAreasInCmsForAdditionalFilm
        {
            get
            {
                if (FinalRTReportRows == null)
                    return null;

                var summary = from r in FinalRTReportRows
                              where r.RemarkText != "RETAKE" //Roopesh: 30-Jun-2012
                              group r by r.Energy.Name into g
                              select new
                              {
                                  Energy = g.Key,
                                  Area = g.Sum(p => p.FilmAreaInCmsAdditionalFilm)
                              }; //TODO: note this exact logic is present in RGReport as well. Whenever making changes here make there too. 

                return summary.ToDictionary(s => s.Energy, s => s.Area);
            }
        }


        public Dictionary<string, float> ExposedEnergyAreasForFirstFilm
        {
            get
            {
                if (FinalRTReportRows == null)
                    return null;

                var summary = from r in FinalRTReportRows
                              group r by r.Energy.Name into g
                              select new
                              {
                                  Energy = g.Key,
                                  Area = g.Sum(p => p.FilmAreaFirstFilm)
                              };

                return summary.ToDictionary(s => s.Energy, s => s.Area);
            }
        }


        public Dictionary<string, float> ExposedEnergyAreasForAdditionalFilm
        {
            get
            {
                if (FinalRTReportRows == null)
                    return null;

                var summary = from r in FinalRTReportRows
                              group r by r.Energy.Name into g
                              select new
                              {
                                  Energy = g.Key,
                                  Area = g.Sum(p => p.FilmAreaAdditionalFilm)
                              };

                return summary.ToDictionary(s => s.Energy, s => s.Area);
            }
        }


        public Dictionary<string, float> ExposedEnergyAreasInCmsForFirstFilm
        {
            get
            {
                if (FinalRTReportRows == null)
                    return null;

                var summary = from r in FinalRTReportRows
                              group r by r.Energy.Name into g
                              select new
                              {
                                  Energy = g.Key,
                                  Area = g.Sum(p => p.FilmAreaInCmsFirstFilm)
                              };

                return summary.ToDictionary(s => s.Energy, s => s.Area);
            }
        }


        public Dictionary<string, float> ExposedEnergyAreasInCmsForAdditionalFilm
        {
            get
            {
                if (FinalRTReportRows == null)
                    return null;

                var summary = from r in FinalRTReportRows
                              group r by r.Energy.Name into g
                              select new
                              {
                                  Energy = g.Key,
                                  Area = g.Sum(p => p.FilmAreaInCmsAdditionalFilm)
                              };

                return summary.ToDictionary(s => s.Energy, s => s.Area);
            }
        }


        public Dictionary<string, float> RetakeEnergyAreasForFirstFilm
        {
            get
            {
                if (FinalRTReportRows == null)
                    return null;

                var summary = from r in FinalRTReportRows
                              where r.RemarkText == "RETAKE"
                              group r by r.Energy.Name into g
                              select new
                              {
                                  Energy = g.Key,
                                  Area = g.Sum(p => p.FilmAreaFirstFilm)
                              };

                return summary.ToDictionary(s => s.Energy, s => s.Area);
            }
        }


        public Dictionary<string, float> RetakeEnergyAreasForAdditionalFilm
        {
            get
            {
                if (FinalRTReportRows == null)
                    return null;

                var summary = from r in FinalRTReportRows
                              where r.RemarkText == "RETAKE"
                              group r by r.Energy.Name into g
                              select new
                              {
                                  Energy = g.Key,
                                  Area = g.Sum(p => p.FilmAreaAdditionalFilm)
                              };

                return summary.ToDictionary(s => s.Energy, s => s.Area);
            }
        }


        public Dictionary<string, float> RetakeEnergyAreasInCmsForFirstFilm
        {
            get
            {
                if (FinalRTReportRows == null)
                    return null;

                var summary = from r in FinalRTReportRows
                              where r.RemarkText == "RETAKE"
                              group r by r.Energy.Name into g
                              select new
                              {
                                  Energy = g.Key,
                                  Area = g.Sum(p => p.FilmAreaInCmsFirstFilm)
                              };

                return summary.ToDictionary(s => s.Energy, s => s.Area);
            }
        }


        public Dictionary<string, float> RetakeEnergyAreasInCmsForAdditionalFilm
        {
            get
            {
                if (FinalRTReportRows == null)
                    return null;

                var summary = from r in FinalRTReportRows
                              where r.RemarkText == "RETAKE"
                              group r by r.Energy.Name into g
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
