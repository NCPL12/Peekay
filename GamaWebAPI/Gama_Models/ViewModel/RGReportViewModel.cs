#nullable disable

using System;
using System.Collections.Generic;

namespace Gama_Model.ViewModel
{
    /// <summary>
    /// This class represents a single Radiography report entry, which forms the basis of all the work done 
    /// by the users of this software
    /// </summary>
    public partial class RGReportViewModel
    {
        public RGReportViewModel()
        {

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

        public bool IsFilmSizeInCms { get; set; }

        public ICollection<RGReportRowViewModel> RGReportRows { get; set; }

        public CoverageViewModel Coverage { get; set; }
        public FixedPatternViewModel FixedPattern { get; set; }
        public ShiftViewModel Shift { get; set; }
        public RGStatusViewModel Status { get; set; }
        /// <summary>
        /// Calculated field that gets the energy area for this particular report
        /// </summary>
        public Dictionary<string, float> EnergyAreas { get; set; }

        public Dictionary<string, float> ExposedEnergyAreas { get; set; }
        public Dictionary<string, float> RetakeEnergyAreas { get; set; }
        public string TotalArea { get; set; }

        public string TotalFilmCount { get; set; }
        public string ExposedTotalArea { get; set; }
        public string RetakeTotalArea { get; set; }
        public bool CanDelete { get; set; }
        public string TotalAreaInCms { get; set; }

        /// <summary>
        /// Calculated field that gets the energy area for this particular report
        /// </summary>
        public Dictionary<string, float> EnergyAreasInCms { get; set; }
        public Dictionary<string, float> ExposedEnergyAreasInCms { get; set; }
        public Dictionary<string, float> RetakeEnergyAreasInCms { get; set; }
        public string ExposedTotalAreaInCms { get; set; }
        public string RetakeTotalAreaInCms { get; set; }

        /// <summary>
        /// Calculated field that gets the energy area for this particular report
        /// </summary>
        public Dictionary<string, float> EnergyAreasForFirstFilm { get; set; }
        public Dictionary<string, float> EnergyAreasForAdditionalFilm { get; set; }
        public Dictionary<string, float> EnergyAreasInCmsForFirstFilm { get; set; }
        public Dictionary<string, float> EnergyAreasInCmsForAdditionalFilm { get; set; }
        public Dictionary<string, float> ExposedEnergyAreasForFirstFilm { get; set; }
        public Dictionary<string, float> ExposedEnergyAreasForAdditionalFilm { get; set; }
        public Dictionary<string, float> ExposedEnergyAreasInCmsForFirstFilm { get; set; }
        public Dictionary<string, float> ExposedEnergyAreasInCmsForAdditionalFilm { get; set; }
        public Dictionary<string, float> RetakeEnergyAreasForFirstFilm { get; set; }
        public Dictionary<string, float> RetakeEnergyAreasForAdditionalFilm { get; set; }
        public Dictionary<string, float> RetakeEnergyAreasInCmsForFirstFilm { get; set; }
        public Dictionary<string, float> RetakeEnergyAreasInCmsForAdditionalFilm { get; set; }

        public string FPNo { get; set; }
        public string CoverageName { get; set; }
        public string FPDescription { get; set; }

        public byte[] getCompanyLogo { get; set; }

        public List<RGReportRowViewModel> Added { get; set; }
        public List<RGReportRowViewModel> Changed { get; set; }
        public List<RGReportRowViewModel> Deleted { get; set; }
        public string StatusText { get; set; }
    }
}
