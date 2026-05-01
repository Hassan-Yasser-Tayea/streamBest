using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace StreamBestDAL.Repositeries
{
    public class UserAuthRepository
    {
        private readonly string _connectionString;
        public UserAuthRepository(string connectionString)
        {
            _connectionString = connectionString;
        }
        public async Task<bool> UpdateToken(string NewToken, int UserID)
        {
            await using SqlConnection conn = new SqlConnection(_connectionString);

            string Query = @"Update  Users
                             set Token=@NewToken,
                                TokenExpiredAt=DATEADD(DAY, 7, GETDATE())
                           where UserID=@UserID and IsDeleted=0";
            await conn.OpenAsync();
            await using SqlCommand cmd = new SqlCommand(Query, conn);
            cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
            cmd.Parameters.Add("@NewToken", SqlDbType.VarChar, 500).Value = NewToken;
            int RowsAffected = await cmd.ExecuteNonQueryAsync();

            if (RowsAffected > 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }
    }
}
