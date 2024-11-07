using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

#nullable disable

namespace Gama_WebAPI.Models
{
    public partial class FPTemplateRow
    {
        public int ID { get; set; }
        public int SlNo { get; set; }
        public string Location { get; set; }
        public string Segment { get; set; }
        public int Thickness { get; set; }
        public int SFD { get; set; }
        public string Designation { get; set; }
        public string Sensitivity { get; set; }
        public string Density { get; set; }
        public int FilmSizeID { get; set; }
        public int FixedPatternTemplateID { get; set; }
        public string ThicknessRange { get; set; }
        public int FilmCount { get; set; }

        public virtual FilmSize FilmSize { get; set; }
        public virtual FixedPatternTemplate FixedPatternTemplate { get; set; }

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
                    return filmSizes.Any() ? filmSizes.First().Name : " ";
                }
            }
            set
            {
                float length, width;
                try
                {
                    String[] dimensions = value.Split('X');
                    width = float.Parse(dimensions[0]);
                    length = float.Parse(dimensions[1]);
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


        int _EnergyID;
        [NotMapped]
        public int EnergyID
        {
            get
            {
                using (var ctx = new RadiographyContext())
                    return Energy.getEnergyForThickness(Thickness, ctx).ID;

            }
            set
            {
                _EnergyID = value;
            }
        }

        string _EnergyName;
        [NotMapped]
        public string EnergyName
        {
            get
            {
                using (var ctx = new RadiographyContext())
                    return Energy.getEnergyForThickness(Thickness, ctx).Name;
            }
            set
            {
                _EnergyName = value;
            }
        }
    }
}
