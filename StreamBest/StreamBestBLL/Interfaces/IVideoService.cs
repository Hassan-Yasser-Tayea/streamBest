using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StreamBestBLL.Services;
using StreamBestDAL.Entities;

namespace StreamBestBLL.Interfaces
{
    public interface IVideoService
    {
         Task<bool> Upload(VideoEntity NewVideo);
        //static abstract Task<bool> UpdateVideo(VideoEntity UpdatedVideo);
    }
}
