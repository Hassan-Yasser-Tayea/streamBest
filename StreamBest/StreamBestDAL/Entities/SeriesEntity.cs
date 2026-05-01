using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StreamBestDAL.Entities
{
    public class SeriesEntity : ContentEntity
    {
        public int SeriesID { get; set; }
        public List<EpisodeEntity> Episodes { get; set;}
    }
}
