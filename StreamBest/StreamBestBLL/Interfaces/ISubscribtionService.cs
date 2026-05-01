using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StreamBestBAL.Services;
using StreamBestDAL.Entities;

namespace StreamBestBLL.Interfaces
{
    public interface ISubscribtionService
    {
       static abstract Task<List<SubscriptionEntity>> GetAll();
       static abstract Task<int> Add(int UserID);
        Task<bool> Delete(int UserID);
        Task<bool> Deactivate (int UserID);
    }
}
