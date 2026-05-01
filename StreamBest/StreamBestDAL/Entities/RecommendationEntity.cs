using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StreamBestDAL.Entities
{
    public class RecommendationEntity
    {
        public int RecommendationID { get; set; }

        public int ContentID { get; set; }

        public int UserID { get; set; }

        public string Reason { get; set; }
    }
}
