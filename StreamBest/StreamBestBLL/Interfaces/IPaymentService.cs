using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StreamBestBAL.Services;
using StreamBestDAL.Entities;

namespace StreamBestBLL.Interfaces
{
    public interface IPaymentService
    {
     static  abstract  Task<int> Add(int UserID);
     static abstract Task<List<PaymentEntity>> GetMyPayments(int UserID);

    }
}
