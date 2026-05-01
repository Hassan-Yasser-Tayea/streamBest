using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StreamBestBLL.Interfaces;
using StreamBestDAL.Models;

namespace StreamBestBAL.Services
{
    public class WatchListService : IWatchListService
    {
     public static async Task<List<WatchListEntity>> Get(int UserID)
        {
            return new List<WatchListEntity>();
        }
        public async Task<bool> Remove(int UserID,int ContentID)
        {
            return true;
        }
        public static async Task<int> Add(int UserID, int ContentID)
        {
            return 0;
        }
    }
}