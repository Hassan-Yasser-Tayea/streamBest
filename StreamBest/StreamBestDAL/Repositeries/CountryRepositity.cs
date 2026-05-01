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
    public class CountryRepositity : ICountryRepositiry
    {
        private readonly string _connectionString;
        public CountryRepositity(string connectionString)
        {
            _connectionString = connectionString;
        }

        public  async Task<List<CountryEntity>> GetAll()
        {
            List<CountryEntity> CountryEntities = new List<CountryEntity>();
            await using SqlConnection conn = new SqlConnection(_connectionString);
            string Query = @"select CountryID,Name as CountryName from Countries;";

            await using SqlCommand cmd = new SqlCommand(Query, conn);

            await conn.OpenAsync();

             using SqlDataReader reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                CountryEntity languageEntity =
                        new CountryEntity()
                        {
                            CountryID = Convert.ToInt32(reader["CountryID"]),
                            CountryName = reader["CountryName"].ToString()
                        };
                CountryEntities.Add(languageEntity);
            }
         return CountryEntities;
        }
    }
}
