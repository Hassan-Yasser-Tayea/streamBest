using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StreamBestDAL.Models
{
    public class WatchListEntity
    {
        public int WatchListID { get; set; }
        public int ContentID { get; set; }
        public int AddedAt { get; set; }
    }
}
