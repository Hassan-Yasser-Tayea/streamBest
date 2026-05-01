using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StreamBestBLL.Interfaces;
using StreamBestDAL.Entities;

namespace StreamBestBAL.Services
{
    public class RatingService : IRatingService
    {
        public static async Task<List<RatingEntity>> GetAll(int ContentID)
        {
            return null;
        }
        public static async Task<int> Add(RatingEntity NewRate)
        {
            return 0;
        }

        public static async Task<bool> Update(RatingEntity UpdateRate)
        {
            return true;
        }
        public  async Task<bool> Delete(int RateID)
        {
            return false;
        }

    }
}
