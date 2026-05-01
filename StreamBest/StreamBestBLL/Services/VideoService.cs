using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StreamBestBLL.Interfaces;
using StreamBestDAL.Entities;
using StreamBestDAL.Repositeries;

namespace StreamBestBLL.Services
{
    public class VideoService : IVideoService
    {
        private readonly VideoRepositiry _vidoeRepositiry;
        public VideoService(string connectionString)
        {
            _vidoeRepositiry = new VideoRepositiry(connectionString);
        }
        public async Task<bool> Upload(int MovieID,string Duration,string VideoURL_480
                                     ,string VideoURL_720,string VideoURL_1080,
                                      bool IsTrailer)
        {
            return await _vidoeRepositiry.Upload(MovieID,Duration,VideoURL_480,VideoURL_720,
                                                  VideoURL_1080,IsTrailer);
        }
    }
}