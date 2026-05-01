using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StreamBestBAL.Services;
using StreamBestDAL.Entities;

namespace StreamBestBLL.Interfaces
{
    public interface IWatchHistroyServie
    {
       static abstract Task<List<WatchHistoryEntity>> GetAll(int UserID);
       static abstract Task<WatchHistoryEntity> Get(int WatchHistoryID);
       static abstract Task<int> Add(int UserID, int contentID);
        Task<bool> Remove(int WatchHistoryID);
        Task<bool> UpdatePosition(TimeSpan LastPostion);
    }
}
