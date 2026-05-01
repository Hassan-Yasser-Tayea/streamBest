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
    public class GenreRepositiry : IGenreRepositiry
    {
        private readonly string _connectionStirng;
        public GenreRepositiry(string connectionStirng)
        {
            _connectionStirng = connectionStirng;
        }
        public  async Task<List<GenreEntity>> GetAll()
        {
            List<GenreEntity> genreEntities = new List<GenreEntity>();

            await using SqlConnection conn =new SqlConnection(_connectionStirng);

            string Query = @"select GenreID,Name as GenreName from Genres";

            await using SqlCommand cmd = new SqlCommand(Query, conn); 

            await conn.OpenAsync();

              SqlDataReader reader =await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                GenreEntity Genre = new GenreEntity()
                {
                    GenreID = Convert.ToInt32(reader["GenreID"]),
                    GenreName = reader["GenreName"].ToString()
                };
                genreEntities.Add(Genre);
            }
        return genreEntities;
        }
    }
}
