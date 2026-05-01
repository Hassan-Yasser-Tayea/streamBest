using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StreamBestBLL.Interfaces;
using StreamBestDAL.Entities;

namespace StreamBestBAL.Services
{
    public class SubscriptionService :ISubscribtionService
    {
        public static async Task<List<SubscriptionEntity>> GetAll()
        {
            return null;
        }
        public static async Task<int> Add(int UserID)
        {
            return 0;
        }
        public  async Task<bool> Delete(int UserID)
        {
            return false;
        }
        public async Task<bool> Deactivate(int UserID)
        {
            return false;
        }
    }

}
