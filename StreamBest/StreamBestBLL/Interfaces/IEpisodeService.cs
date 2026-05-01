using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StreamBestBAL.Services;
using StreamBestDAL.Entities;

namespace StreamBestBLL.Interfaces
{
    public interface IEpisodeService
    {
       static abstract Task<List<EpisodeEntity>> GetAll(int SeriesID);
       static abstract Task<EpisodeEntity> GetEpisode(int EpisodeID);
     static  abstract Task<int> Add(EpisodeEntity Newepisode);
        Task<bool> Delete(int EpisodeID);
        Task<bool> Update(EpisodeEntity UpdatedEpisode);
    }
}
