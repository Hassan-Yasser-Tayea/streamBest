using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StreamBestBAL.Services;
using StreamBestDAL.Models;

namespace StreamBestBLL.Interfaces
{
    public interface IWatchListService
    {
       static abstract Task<List<WatchListEntity>> Get(int UserID);
        Task<bool> Remove(int UserID,int ContentID);
       static abstract Task<int> Add(int UserID, int contentID);
    }
}
