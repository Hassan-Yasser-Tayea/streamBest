using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StreamBestBLL.Interfaces;
using StreamBestDAL.Entities;

namespace StreamBestBAL.Services
{
    public class PaymentService :IPaymentService
    {
        public static async Task<int> Add(int UserID)
        {
            return 0;
        }
        public static async Task<List<PaymentEntity>> GetMyPayments(int UserID)
        {
            return null;
        }
    }
}
