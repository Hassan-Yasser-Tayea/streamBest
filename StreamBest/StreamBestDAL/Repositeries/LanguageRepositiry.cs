using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using StreamBestDAL.Entities;
using StreamBestDAL.Interfaces;

namespace StreamBestDAL.Repositeries
{
    public class LanguageRepositiry : ILanguageRepositiry
    {
        private readonly string _ConnectionString;
        public LanguageRepositiry(string connectionString) {
            _ConnectionString = connectionString;
        }
        public  async Task<List<LanguageEntity>> GetAll()
        {
            List<LanguageEntity> Entities = new List<LanguageEntity>();

            await using SqlConnection conn = new SqlConnection(_ConnectionString);

            string Query = @"select LanguageID,Name as LanguageName from Languages;";

            await using SqlCommand cmd = new SqlCommand(Query, conn);

            await conn.OpenAsync();

            await using SqlDataReader reader = await cmd.ExecuteReaderAsync();

            while(await reader.ReadAsync())
            {
                LanguageEntity Entity = new LanguageEntity()
                {
                    LanguageID = Convert.ToInt32(reader["LanguageID"]),
                    LangaugeName= reader["LanguageName"].ToString()
                };

                Entities.Add(Entity);
            }
            
            return Entities;
        }
    }
}
