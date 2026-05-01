using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StreamBestBLL.Interfaces;
using StreamBestDAL.Entities;
using StreamBestDAL.Repositeries;

namespace StreamBestBAL.Services
{
    public class PlanService : IPlanService
    {
        private readonly PlanRespositiry _planRepositity;
        public PlanService(string connectionString) { 
            _planRepositity = new PlanRespositiry(connectionString);
        
        }
        public  async Task<PlanEntity> GetPlan(int PlanID)
        {
            return null;
        }

        public  async Task<List<PlanEntity>> GetPlans()
        {
            List<PlanEntity> Entities = await _planRepositity.GetPlans();

            if(Entities.Count > 0)
            {
                return Entities;
            }else
            {
                return null;
            }
        }

        public  async Task<int> Add(PlanEntity NewPlan)
        {
            return 0;
        }

        public async Task<bool> Delete(int PlanID)
        {
            return false;
        }
        public  async Task<bool> Update(PlanEntity UpdatedPlan)
        {
            return false;
        }
    }
}
