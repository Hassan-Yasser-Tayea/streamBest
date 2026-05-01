using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StreamBestDAL.Entities
{
    public class VideoEntity
    {
        public int? ViewCount { get; set; }
        public string? Duration { get; set; }
        public string? VideoURL_480 { get; set; }
        public string? VideoURL_720 { get; set; }
        public string? VideoURL_1080 { get; set; }
        public bool? IsTrailer { get; set; }
    }
}
