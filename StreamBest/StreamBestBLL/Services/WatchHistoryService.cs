using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StreamBestBLL.Interfaces;
using StreamBestDAL.Entities;

namespace StreamBestBAL.Services
{
    public class WatchHistoryService : IWatchHistroyServie
    {
        public static async Task<List<WatchHistoryEntity>> GetAll(int UserID)
        {
            return null;
        }

        public static async Task<WatchHistoryEntity> Get(int WatchHistoryID)
        {
            return null;
        }
        public static async Task<int> Add(int UserIdD,int ContentID)
        {
            return 0;
        }
        public async Task<bool> Remove(int WatchHistoryID)
        {
            return false;
        }
        public async Task<bool> UpdatePosition(TimeSpan LastPosition)
        {
            return false;
        }
    }
}
