using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StreamBestBAL.Services;
using StreamBestBLL.Services;
using StreamBestDAL.Entities;

namespace StreamBestBLL.Interfaces
{
    public interface ISeriesService
    {
       static abstract Task<List<SeriesEntity>> GetAll();
        Task<bool> Delete(int ContentID);
        Task<bool> Update(SeriesEntity Updatedseries);
       static abstract Task<int> Add(SeriesEntity AddedSeries);
        Task<int> AddTrailer(VideoEntity Trailer, int ContentID);
    }
}
