using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StreamBestDAL.Entities
{
    public class WatchHistoryEntity
    {
        public int HistoryID { get; set; }

        public int UserID { get; set; }

        public int ContentID { get; set; }

        public TimeSpan LastPosition { get; set; } // آخر نقطة وقف عندها المستخدم في الفيديو

        public DateTime WatchAt { get; set; } // وقت المشاهدة
    }

}
