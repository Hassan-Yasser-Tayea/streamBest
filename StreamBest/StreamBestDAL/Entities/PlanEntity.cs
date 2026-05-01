using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StreamBestDAL.Entities
{
    public class PlanEntity
    {
        public int PlanID { get; set; }
        public string PlanName { get; set; }
        public decimal Price { get; set; }
        public int MaxDevices { get; set; }
        public string MaxQuality { get; set; } // مثلاً 480p, 720p, 1080p
    }
}
