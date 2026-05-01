using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StreamBestBLL.Interfaces;
using StreamBestBLL.Services;
using StreamBestDAL.Entities;

namespace StreamBestBAL.Services
{
    public class SeriesService : ContentService,ISeriesService
    {
        public static async Task<List<SeriesEntity>> GetAll()
        {
            return new List<SeriesEntity>();
        }
        public async Task<bool> Delete(int SeriesID)
        {
            return false;
        }
        public async Task<bool> Update(SeriesEntity UpdatedSeries)
        {
            return false;
        }
        public static async Task<int> Add(SeriesEntity NewSeries)
        {
            return 0;
        }
        public async Task<int> AddTrailer(VideoEntity Trailer,int ContentID)
        {
            return 0;
        }
    }
}
