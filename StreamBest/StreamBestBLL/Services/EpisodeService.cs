using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StreamBestBLL.Interfaces;
using StreamBestBLL.Services;
using StreamBestDAL.Entities;

namespace StreamBestBAL.Services
{
    public class EpisodeService : VideoService, IEpisodeService
    {
        public static async Task<List<EpisodeEntity>> GetAll(int SeriesID)
        {
            return new List<EpisodeEntity>();
        }
        public static async Task<EpisodeEntity> GetEpisode(int EpisodeID)
        {
            return new EpisodeEntity();
        }
        public static async Task<int> Add(EpisodeEntity NewEpisode)
        {
            return 0;
        }
        public async Task<bool> Delete(int EpisodeID)
        {
            return false;
        }
        public async Task<bool> Update(EpisodeEntity UpdatedEpisode)
        {
            return false;
        }
    }
}
