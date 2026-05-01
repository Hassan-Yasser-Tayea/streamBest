using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StreamBestBAL.Services;
using StreamBestDAL.Entities;

namespace StreamBestBLL.Interfaces
{
    public interface IPlanService
    {
      Task<List<PlanEntity>> GetPlans();
      Task<PlanEntity> GetPlan(int PlanID);
      Task<int> Add(PlanEntity NewPlan);
      Task<bool> Delete(int PlanID);
      Task<bool> Update (PlanEntity NewPlan);
    }
}
