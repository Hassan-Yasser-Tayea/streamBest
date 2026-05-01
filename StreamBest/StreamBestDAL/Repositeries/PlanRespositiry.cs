using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using StreamBestDAL.Entities;
using StreamBestDAL.Interfaces;

namespace StreamBestDAL.Repositeries
{
    public class PlanRespositiry : IPlanRepositiry
    {
        private readonly string ConnectionString;
        public PlanRespositiry(string connectionString)
        {
            ConnectionString = connectionString;
        }

        public  async Task<List<PlanEntity>> GetPlans()
        {
            List<PlanEntity> PlanEntities = new List<PlanEntity>();
            await using SqlConnection conn = new SqlConnection(ConnectionString);
            string Query = @"select PlanID,Name as PlanName,Price,MaxDevices,MaxQuality from plans
            where IsDeleted =0";

            await using SqlCommand cmd = new SqlCommand(Query, conn);

            await conn.OpenAsync();
            using SqlDataReader reader =await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                PlanEntity PlanEntity = new PlanEntity()
                {
                   PlanID=  Convert.ToInt32(reader["PlanID"]),
                  PlanName=  reader["PlanName"].ToString(),
                  Price=  Convert.ToDecimal(reader["Price"]),
                  MaxDevices=  Convert.ToInt32(reader["MaxDevices"]),
                  MaxQuality=  reader["MaxQuality"].ToString()
                };
                PlanEntities.Add(PlanEntity);
            }
        return PlanEntities;
        }
    }
}
