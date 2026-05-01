using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StreamBestBAL.Services;
using StreamBestDAL.Entities;

namespace StreamBestBLL.Interfaces
{
    public interface IRatingService
    {
       static abstract Task<List<RatingEntity>> GetAll(int ContentID);
       static abstract Task<int> Add(RatingEntity NewRate);
       static abstract Task<bool> Update(RatingEntity UpdatedRate);
        Task<bool> Delete(int RateID);
    }
}
