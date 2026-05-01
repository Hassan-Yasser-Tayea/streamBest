namespace StreamBestApi.Models.Movie
{
    public class AddMovieRequest
    {

        public int GenreID { get; set; }

        public int CountryID { get; set; }

        public int LanguageID { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public string Duration { get; set; }


        public int ReleaseYear { get; set; }

        public string Cast { get; set; }
        public int SeasonCount { get; set; }

        public string Token { get; set; }
    }

    public class UpdateMovieRequest
    {

        public int MovieID { get; set; }
        public int GenreID { get; set; }

        public int CountryID { get; set; }

        public int LanguageID { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public string Duration { get; set; }


        public int ReleaseYear { get; set; }

        public string Cast { get; set; }
        public string Token { get; set; }
    }
}
