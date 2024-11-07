using Gama_Utilities.Utility;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

#nullable disable

namespace Gama_Model.ViewModel
{
    public partial class FinalRTReportRowViewModel
    {
        public int ID { get; set; }
        public int EnergyID { get; set; }
        public int FilmSizeID { get; set; }

        public virtual EnergyViewModel Energy { get; set; }
        public virtual FilmSizeViewModel FilmSize { get; set; }
        public int SlNo { get; set; }
        public string Location { get; set; }
        public string Segment { get; set; }
        public int Thickness { get; set; }
        public string ThicknessRange { get; set; }
        public int SFD { get; set; }
        public string Designation { get; set; }
        public string Sensitivity { get; set; }
        public string Density { get; set; }
        public int FilmCount { get; set; }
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
        public int? RemarkID { get; set; }
        public RemarkViewModel Remark { get; set; }        
        public int? TechnicianID { get; set; }
        public TechnicianViewModel Technician { get; set; }
        public int? WelderID { get; set; }
        public WelderViewModel Welder { get; set; }
        public int FinalRTReportID { get; set; }
        public int? RetakeReasonID { get; set; }
        public RetakeReasonViewModel RetakeReason { get; set; }


        /// <summary>
        /// This will determine the cause for this row in the first place - necessary to track this separately from remark
        /// 
        /// For eg, in a first report, the cause for the row will be FRESH but the remark could be REPAIR. In this case, the next report will have a corresponding row 
        /// whose cause is REPAIR which can again have different REMARK such as REPAIR or RESHOOT or ACCEPTABLE
        /// </summary>
        public RGReportRowTypeViewModel RowType { get; set; }
        public int RowTypeID { get; set; }

        public string FilmSizestring
        {
            get;
            set;
        }

        public string FilmSizeWithCount
        {
            get;
            set;
        }

        /// <summary>
        /// Only for setting or seeing Remark by using a string value
        /// </summary>
        public string RemarkText
        {
            get;
            set;
        }

        /// <summary>
        /// Only for setting or seeing Welder by using a string value
        /// </summary>
        public string WelderText
        {
            get;
            set;
        }

        /// <summary>
        /// Only for setting or seeing Technician by using a string value
        /// </summary>
        public string TechnicianText
        {
            get;
            set;
        }

        /// <summary>
        /// Technique used for this measurement
        /// </summary>
        public string Technique { get; set; }

        /// <summary>
        /// Gets a combination of location and segment - for eg, if location is LN and segment is 1-2, then 
        /// this returns LN1-LN2
        /// </summary>
        public string LocationAndSegment
        {
            get
            {
                //very rarely this should happen, but check none-the-less
                if (string.IsNullOrEmpty(Location) || string.IsNullOrEmpty(Segment))
                {
                    if (string.IsNullOrEmpty(Location) && string.IsNullOrEmpty(Segment))
                        return "";
                    else
                        return string.IsNullOrEmpty(Location) ? Segment : Location;
                }

                //if location is LN and segment is 1-2, return LN1-LN2
                var segments = Segment.Split('-');
                var joined = segments.Select(p => Location + p);
                return string.Join("-", joined);
            }
        }

        public float FilmArea { get; set; }

        public float FilmAreaFirstFilm { get; set; }

        public float FilmAreaAdditionalFilm
        { get; set; }

        /// <summary>
        /// Only for setting or seeing Retake Reason by using a string value
        /// </summary>
        public string RetakeReasonText
        {
            get;
            set;
        }

        public float FilmAreaInCms
        { get; set; }

        public float FilmAreaInCmsFirstFilm
        { get; set; }

        public float FilmAreaInCmsAdditionalFilm
        { get; set; }

        public string FilmSizeWithCountInCms
        {
            get;
            set;
        }
    }
}
