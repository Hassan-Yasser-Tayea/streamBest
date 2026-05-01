using StreamBestDAL.Entities;

namespace StreamBestApi.Models.Video
{
    public class UploadMovieRequest
    {
        public string Token { get; set; }
       public int VideoID { get; set; }
       public string Duration { get; set; }
        public string VideoURL_480 { get; set; }
        public string VideoURL_720 { get;set; }
        public string VideoURL_1080 { get;set; }
        public bool IsTrailer { get; set; }
    }
}
