using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StreamBestDAL.Entities
{
    public class RatingEntity
    {
        public int RatingID { get; set; }

        public int UserID { get; set; }

        public int ContentID { get; set; }

        public decimal Score { get; set; }
    }
}
