namespace StreamBestApi.Models
{
    public class GetMovieRequest
    {
      public int  MovieID { get; set; } 
      public string  GenreName {  get; set; }
      public string CountryName {  get; set; }
      public string LanguageName {  get; set; }
      public string? Title {  get; set; }
     public string?  Description { get;set; }
     public string? Duration {  get; set; }
     public int?  ViewCount { get; set; }
     public int ReleaseYear { get; set; }
    public string  Cast { get; set; }
    public string? TrailerURL { get; set; }
    public string? PosterURL { get; set; }
    public float? RatingAverage { get; set; }
    public string? VideoURL_480 { get; set; }
    public string? VideoURL_720 { get; set; }
    public string? VideoURL_1080{ get; set; }

    }
}
