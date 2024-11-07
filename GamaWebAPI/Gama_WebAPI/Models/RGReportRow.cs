using Gama_Utilities.Utility;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

#nullable disable

namespace Gama_WebAPI.Models
{
    public partial class RGReportRow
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
        public int? FPSLNo { get; set; }
        public string ThicknessRange { get; set; }
        public int FilmCount { get; set; }
        public string Technique { get; set; }
        public int? RetakeReasonID { get; set; }

        public virtual Energy Energy { get; set; }
        public virtual FilmSize FilmSize { get; set; }
        public virtual Remark Remark { get; set; }
        public virtual RetakeReason RetakeReason { get; set; }
        public virtual RGReport RGReport { get; set; }
        public virtual RGReportRowType RowType { get; set; }
        public virtual Technician Technician { get; set; }
        public virtual Welder Welder { get; set; }


        private string _observations;

        //ensure that the findings and classifications are calculated as and when observations are updated
        public string Observations
        {
            get { return _observations; }
            set
            {
                _observations = value;
             //   var split = _observations.SplitObservation();
                //Findings = split.Item1;
               // Classifications = split.Item2;
            }
        }

        //observations split into finding and classification
        //[NotMapped]
        //public String Findings { get; set; }

        //[NotMapped]
        //public string Classifications { get; set; }



        [NotMapped]
        public string FilmSizeWithCount
        {
            get
            {

                string FilmSizeWithCount = this.FilmSizeString + ((this.FilmCount > 1) ? ("X" + this.FilmCount.ToString()) : String.Empty);
                //to show as 8X9X2 if there are two films of sizes 8X9
                return FilmSizeWithCount;
            }
        }

        [NotMapped]
        public String FilmSizeString
        {
            get
            {
                if (this.FilmSizeID == 0) return " ";
                //TODO: see if context can be injected instead of using like this
                using (var ctx = new RadiographyContext())
                {
                    var filmSizes = ctx.FilmSizes.Where(p => p.ID == this.FilmSizeID);
                    if (filmSizes.Any())
                        return filmSizes.First().Name;
                    else
                        return " ";
                }
            }
            set
            {
                float length, width;
                try
                {
                    var dimensions = value.Split('X');
                    length = float.Parse(dimensions[0]);
                    width = float.Parse(dimensions[1]);
                }
                catch
                {
                    return;
                }

                using (var ctx = new RadiographyContext())
                {
                    var filmsizes = ctx.FilmSizes.Where(p => p.Length == length && p.Width == width);
                    if (filmsizes.Any())
                    {
                        this.FilmSizeID = filmsizes.First().ID;
                    }
                }
            }
        }

        /// <summary>
        /// Only for setting or seeing Energy by using a string value
        /// </summary>
        [NotMapped]
        public string EnergyText
        {
            get
            {
                if (this.EnergyID == 0) return " ";
                //TODO: see if context can be injected instead of using like this
                using (var ctx = new RadiographyContext())
                {
                    var remarks = ctx.Energies.Where(p => p.ID == this.EnergyID);
                    return remarks.Any() ? remarks.First().Name : " ";
                }
            }
            set
            {
                using (var ctx = new RadiographyContext())
                {
                    try
                    {
                        this.EnergyID = Energy.getEnergyFromName(value, ctx).ID;
                    }
                    catch
                    {
                        //do nothing
                    }
                }
            }
        }


        /// <summary>
        /// Only for setting or seeing Remark by using a string value
        /// </summary>
        [NotMapped]
        public string RemarkText
        {
            get
            {
                if (this.RemarkID == 0 || this.RemarkID == null) return " ";
                //TODO: see if context can be injected instead of using like this
                using (var ctx = new RadiographyContext())
                {
                    var remarks = ctx.Remarks.Where(p => p.ID == this.RemarkID);
                    return remarks.Any() ? remarks.First().Value : " ";
                }
            }
            set
            {
                using (var ctx = new RadiographyContext())
                {
                    try
                    {
                        this.RemarkID = Remark.getRemark(value, ctx).ID;
                    }
                    catch
                    {
                        //do nothing
                    }
                }
            }
        }

        /// <summary>
        /// Only for setting or seeing Welder by using a string value
        /// </summary>
        [NotMapped]
        public string WelderText
        {
            get
            {
                if (this.WelderID == 0 || this.WelderID == null) return " ";
                //TODO: see if context can be injected instead of using like this
                using (var ctx = new RadiographyContext())
                {
                    var welders = ctx.Welders.Where(p => p.ID == this.WelderID);
                    return welders.Any() ? welders.First().Name : " ";
                }
            }
            set
            {
                using (var ctx = new RadiographyContext())
                {
                    try
                    {
                        this.WelderID = Welder.getWelder(value, ctx).ID;
                    }
                    catch
                    {
                        //do nothing
                    }
                }
            }
        }

        /// <summary>
        /// Only for setting or seeing Technician by using a string value
        /// </summary>
        [NotMapped]
        public string TechnicianText
        {
            get
            {
                if (this.TechnicianID == 0 || this.TechnicianID == null) return " ";
                //TODO: see if context can be injected instead of using like this
                using (var ctx = new RadiographyContext())
                {
                    var technicians = ctx.Technicians.Where(p => p.ID == this.TechnicianID);
                    return technicians.Any() ? technicians.First().Name : " ";
                }
            }
            set
            {
                using (var ctx = new RadiographyContext())
                {
                    try
                    {
                        this.TechnicianID = Technician.getTechnician(value, ctx).ID;
                    }
                    catch
                    {
                        //do nothing
                    }
                }
            }
        }

        /// <summary>
        /// Gets a combination of location and segment - for eg, if location is LN and segment is 1-2, then 
        /// this returns LN1-LN2
        /// </summary>
        [NotMapped]        
        public string LocationAndSegment
        {
            get
            {
                //Commnted to fix location segment issue - dec 19 2015
                //if (string.IsNullOrEmpty(this.Location) || string.IsNullOrEmpty(this.Segment))
                //{
                //    return "";
                //}

                //very rarely this should happen, but check none-the-less
                if (string.IsNullOrEmpty(this.Location) && string.IsNullOrEmpty(this.Segment))
                {
                    return "";
                }

                if (string.IsNullOrEmpty(this.Location) && !string.IsNullOrEmpty(this.Segment))
                {
                    return this.Segment;
                }

                if (!string.IsNullOrEmpty(this.Location) && string.IsNullOrEmpty(this.Segment))
                {
                    return this.Location;
                }

                //if location is LN and segment is 1-2, return LN1-LN2
                var segments = this.Segment.Split('-');
                var joined = segments.Select(p => this.Location + p);
                return String.Join("-", joined);
            }
            set { }
        }

        [NotMapped]        
        public float FilmArea
        {
            get { return FilmSize == null ? 0 : FilmSize.Area * FilmCount; }
        }

        [NotMapped]        
        public float FilmAreaFirstFilm
        {
            get { return FilmSize == null ? 0 : FilmSize.Area * 1; }
        }

        [NotMapped]        
        public float FilmAreaAdditionalFilm
        {
            get { return FilmSize == null ? 0 : FilmCount > 1 ? FilmSize.Area * (FilmCount - 1) : 0; }
        }

        /// <summary>
        /// Only for setting or seeing Remark by using a string value
        /// </summary>
        [NotMapped]
        public string RetakeReasonText
        {
            get
            {
                if (this.RetakeReasonID == 0 || this.RetakeReasonID == null) return " ";
                //TODO: see if context can be injected instead of using like this
                using (var ctx = new RadiographyContext())
                {
                    var retakeReasons = ctx.RetakeReasons.Where(p => p.ID == this.RetakeReasonID);
                    return retakeReasons.Any() ? retakeReasons.First().Value : " ";
                }
            }
            set
            {
                using (var ctx = new RadiographyContext())
                {
                    try
                    {
                        this.RetakeReasonID = RetakeReason.getRetakeReasons(value, ctx).ID;
                    }
                    catch
                    {
                        //do nothing
                    }
                }
            }
        }

        [NotMapped]
        public string FilmSizeWithCountInCms
        {
            get
            {

                string FilmSizeWithCount = this.FilmSizeStringInCms + ((this.FilmCount > 1) ? ("X" + this.FilmCount.ToString()) : String.Empty);
                //to show as 8X9X2 if there are two films of sizes 8X9
                return FilmSizeWithCount;
            }
        }

        [NotMapped]
        public String FilmSizeStringInCms
        {
            get
            {
                if (this.FilmSizeID == 0) return " ";
                //TODO: see if context can be injected instead of using like this
                using (var ctx = new RadiographyContext())
                {
                    var filmSizes = ctx.FilmSizes.Where(p => p.ID == this.FilmSizeID);
                    if (filmSizes.Any())
                        return filmSizes.First().NameInCms;
                    else
                        return " ";
                }
            }
            set
            {
                float length, width;
                try
                {
                    var dimensions = value.Split('X');
                    length = float.Parse(dimensions[0]);
                    width = float.Parse(dimensions[1]);
                }
                catch
                {
                    return;
                }

                using (var ctx = new RadiographyContext())
                {
                    var filmsizes = ctx.FilmSizes.Where(p => p.LengthInCms == length && p.WidthInCms == width);
                    if (filmsizes.Any())
                    {
                        this.FilmSizeID = filmsizes.First().ID;
                    }
                }
            }
        }

        [NotMapped]        
        public float FilmAreaInCms
        {
            get { return FilmSize == null ? 0 : FilmSize.AreaInCms * FilmCount; }
        }

        [NotMapped]        
        public float FilmAreaInCmsFirstFilm
        {
            get { return FilmSize == null ? 0 : FilmSize.AreaInCms * 1; }
        }

        [NotMapped]       
        public float FilmAreaInCmsAdditionalFilm
        {
            get { return FilmSize == null ? 0 : FilmCount > 1 ? FilmSize.AreaInCms * (FilmCount - 1) : 0; }
        }
    }
}
