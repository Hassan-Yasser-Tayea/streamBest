using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StreamBestDAL.Entities
{
    public class MovieEntity : ContentEntity
    {
        public int MovieID { get; set; }

        public VideoEntity Video { get; set; }
    }
}
