using Gama_Utilities.Utility;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text.Json.Serialization;

#nullable disable

namespace Gama_Model.ViewModel
{
    public partial class RGReportRowViewModel
    {
        public int ID { get; set; }
        public int SlNo { get; set; }
        public string Location { get; set; }
        public string Segment { get; set; }
        public int Thickness { get; set; }
        public int EnergyID { get; set; }
        public int SFD { get; set; }
        public string Designation { get; set; }
        public string Sensitivity { get; set; }
        public string Density { get; set; }
        public int FilmSizeID { get; set; }
        public int? RemarkID { get; set; }
        public int? TechnicianID { get; set; }
        public int? WelderID { get; set; }
        public int RGReportID { get; set; }
        public int RowTypeID { get; set; }

        //note not doing composition here - instead just saving FPRowSLNo here which can be nullable
        public int? FPSLNo { get; set; }
        public string ThicknessRange { get; set; }
        //added by Roopesh: 26-May-2012 - need to allow multiple films in a row
        public int FilmCount { get; set; }

        //This will be shown only in the address stickers, not in any of the casting report printouts. 
        public string Technique { get; set; }
        public int? RetakeReasonID { get; set; }

        public EnergyViewModel Energy { get; set; }
        public FilmSizeViewModel FilmSize { get; set; }
        public RemarkViewModel Remark { get; set; }
        public RetakeReasonViewModel RetakeReason { get; set; }
        [JsonIgnore]
        public RGReportViewModel RGReport { get; set; }
        public RGReportRowTypeViewModel RowType { get; set; }
        public TechnicianViewModel Technician { get; set; }
        public WelderViewModel Welder { get; set; }

        //ensure that the findings and classifications are calculated as and when observations are updated
        private string _observations;

        //ensure that the findings and classifications are calculated as and when observations are updated
        public string Observations
        {
            get { return _observations; }
            set
            {
                _observations = value;
                var split = _observations.SplitObservation();
                Findings = split.Item1;
                Classifications = split.Item2;
            }
        }

        //observations split into finding and classification
        public string Findings { get; set; }
        public string Classifications { get; set; }
        public string FilmSizeWithCount { get; set; }
        public string FilmSizeString { get; set; }
        public string EnergyText { get; set; }
        public string RemarkText { get; set; }
        public string WelderText { get; set; }
        public string TechnicianText { get; set; }
        public string LocationAndSegment { get; set; }
        public float FilmArea { get; set; }
        public float FilmAreaFirstFilm { get; set; }
        public float FilmAreaAdditionalFilm { get; set; }
        public string RetakeReasonText { get; set; }
        public string FilmSizeWithCountInCms { get; set; }
        public string FilmSizeStringInCms { get; set; }
        public float FilmAreaInCms { get; set; }
        public float FilmAreaInCmsFirstFilm { get; set; }
        public float FilmAreaInCmsAdditionalFilm { get; set; }        
    }

}
