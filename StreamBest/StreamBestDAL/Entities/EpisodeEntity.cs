using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StreamBestDAL.Entities
{
    public class EpisodeEntity
    {
        public int EpisodeID { get; set; }
        public int SeriesID { get; set; }
        public int SeasonNumber { get; set; }
        public int EpisodeNumber { get; set; }
    }
}
