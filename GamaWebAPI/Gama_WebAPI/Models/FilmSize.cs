using System;
using System.Collections.Generic;

#nullable disable

namespace Gama_WebAPI.Models
{
    public partial class FilmSize
    {
        public FilmSize()
        {
            FinalRTReportRows = new HashSet<FinalRTReportRow>();
            FPTemplateRows = new HashSet<FPTemplateRow>();
            RGReportRows = new HashSet<RGReportRow>();
        }

        public int ID { get; set; }
        public float Width { get; set; }
        public float Length { get; set; }
        public float WidthInCms { get; set; }
        public float LengthInCms { get; set; }

        public virtual ICollection<FinalRTReportRow> FinalRTReportRows { get; set; }
        public virtual ICollection<FPTemplateRow> FPTemplateRows { get; set; }
        public virtual ICollection<RGReportRow> RGReportRows { get; set; }

        /// <summary>
        /// Returns the name in the format Height X Width
        /// </summary>
        public String Name
        {
            get
            {
                if (Length > Width)
                    return String.Concat(Length.ToString(),
                    "X",
                    Width.ToString());
                else
                    return String.Concat(Width.ToString(),
                    "X",
                    Length.ToString());
            }
        }

        public float Area
        {
            get
            {
                return Width * Length;
            }

            // ReSharper disable ValueParameterNotUsed
            private set
            // ReSharper restore ValueParameterNotUsed
            {

            }
        }

        /// <summary>
        /// Returns the name in the format Height X Width
        /// </summary>
        public String NameInCms
        {
            get
            {
                if (LengthInCms > WidthInCms)
                    return String.Concat(LengthInCms.ToString(),
                    "X",
                    WidthInCms.ToString());
                else
                    return String.Concat(WidthInCms.ToString(),
                    "X",
                    LengthInCms.ToString());
            }
        }

        public float AreaInCms
        {
            get
            {
                return WidthInCms * LengthInCms;
            }

            // ReSharper disable ValueParameterNotUsed
            private set
            // ReSharper restore ValueParameterNotUsed
            {

            }
        }
    }
}
