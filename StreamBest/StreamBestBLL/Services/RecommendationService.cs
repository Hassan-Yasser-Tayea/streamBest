using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StreamBestBLL.Interfaces;
using StreamBestDAL.Entities;

namespace StreamBestBAL.Services
{
    public class RecommendationService : IRecommendationService
    {
        public static async Task<List<ContentEntity>> GetRelatedContent(int UserID)
        {
            return null;
        }
    }
}
