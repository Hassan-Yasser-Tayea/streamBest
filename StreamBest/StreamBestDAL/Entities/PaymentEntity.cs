using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StreamBestDAL.Entities
{
    public class PaymentEntity
    {
        public int PaymentID { get; set; }

        public int PlanID { get; set; }

        public int UserID { get; set; }

        public string PaymentMethod { get; set; }

        public string PaymentStatus { get; set; }
    }
}
