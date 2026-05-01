using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using StreamBestDAL.Entities;

namespace StreamBestDAL.Repositeries
{
    public class VideoRepositiry
    {
        private readonly string _connectionString;

        public VideoRepositiry(string connectionString)
        {
            _connectionString = connectionString;
        }
        public async Task<bool> Upload(int MovieID, string Duration, string VideoURL_480
                                     , string VideoURL_720, string VideoURL_1080,
                                      bool IsTrailer)
        {
         await using SqlConnection conn = new SqlConnection(_connectionString);
            string Query = @"update Videos
                            set Duration=@Duration,
	                            VideoURL_480=@VideoURL_480,
	                            VideoURL_720=@VideoURL_720,
	                            VideoURL_1080=@VideoURL_1080
                            where VideoID=(select VideoID from Movies
			           	where MovieID=@MovieID and IsDeleted=0)";
          await using  SqlCommand cmd = new SqlCommand(Query, conn);
            cmd.Parameters.Add("@MovieID",SqlDbType.Int).Value=MovieID;
            cmd.Parameters.Add("@Duration",SqlDbType.NVarChar,20).Value=Duration;
            cmd.Parameters.Add("@VideoURL_480", SqlDbType.NVarChar, -1).Value=VideoURL_480;
            cmd.Parameters.Add("@VideoURL_720", SqlDbType.NVarChar, -1).Value=VideoURL_720;
            cmd.Parameters.Add("@VideoURL_1080", SqlDbType.NVarChar, -1).Value=VideoURL_1080;

            int RowsAffected =await cmd.ExecuteNonQueryAsync();

            if (RowsAffected > 0)
            {
                return true;
            }else
            {
                return false;
            }
        }
    }
}
