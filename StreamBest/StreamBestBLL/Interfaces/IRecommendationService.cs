using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StreamBestBAL.Services;
using StreamBestDAL.Entities;

namespace StreamBestBLL.Interfaces
{
    public interface IRecommendationService
    {
      static abstract  Task<List<ContentEntity>> GetRelatedContent(int UserID);
    }
}
