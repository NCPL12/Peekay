using System;
using System.Collections.Generic;

#nullable disable

namespace Gama_Model.ViewModel
{
    public partial class FilmSizeViewModel
    {
        public FilmSizeViewModel()
        {
        }

        public int ID { get; set; }
        public float Width { get; set; }
        public float Area { get; set; }
        public float Length { get; set; }
        public float WidthInCms { get; set; }
        public float LengthInCms { get; set; }
        public float AreaInCms { get; set; }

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
    }
}
