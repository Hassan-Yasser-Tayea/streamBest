using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StreamBestDAL.Interfaces;

namespace StreamBestDAL.Entities
{
    public class ContentEntity : VideoEntity
    {

        public int ContentID { get; set; }
        public string ContentType { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }

        public int GenreID { get; set; }
        public int CountryID { get; set; }
        public int LanguageID { get; set; }


        public string GenreName { get; set; }
        public string CountryName { get; set; }
        public string LanguageName {get; set; }
        public int ViewsCount { get; set; }
        public int ReleaseYear { get; set; }
        public string? Cast { get; set; }
        public string? TrailerURL { get; set; }
        public string? PosterURL { get; set; }
        public float RatingAverage { get; set; }
        public int SeasonCount { get; set; }
    }
}
