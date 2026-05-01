using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Azure;
using Microsoft.Data.SqlClient;
using StreamBestDAL.Entities;
namespace StreamBestDAL.Repositeries
{
    public class UserRepositry
    {
        private  readonly string _connectionString;
        public UserRepositry(string connectionString)
        {
            _connectionString = connectionString;
        }
      public   async Task<UserEntity> GetUser(string Email)
         {
            UserEntity User = null;
            await using SqlConnection conn = new SqlConnection(_connectionString);

            string Query = @"select U.UserID,R.Name as RoleName,
                                    FirstName,LastName,PasswordHash,
                                    Email,ProfileImageURL,IsActive from Users as U
                                    inner join People as P on U.PersonID = P.PersonID
                                    inner join Roles as R on U.RoleID = R.RoleID
                                    where P.Email=@Email and U.IsDeleted=0";
            await using SqlCommand cmd = new SqlCommand(Query, conn);

            cmd.Parameters.Add("@Email", SqlDbType.NVarChar,100).Value = Email;
            try
            {
                await conn.OpenAsync();
                using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        User = new UserEntity ()
                        {
                           UserID= Convert.ToInt32(reader["UserID"]),
                           RoleName=  reader["RoleName"].ToString(),
                           FirstName= reader["FirstName"].ToString(),
                           LastName= reader["LastName"].ToString(),
                           PasswordHash= reader["PasswordHash"].ToString(),
                           Email=reader["Email"].ToString(),
                           ProfileImageURL = reader["ProfileImageURL"].ToString(),
                           IsActive= Convert.ToBoolean(reader["IsActive"])
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                return null;
            }
            return User;
        }
        public  async Task<UserEntity> GetUserByToken(string Token)
        {
            UserEntity User = null;
            await using SqlConnection conn = new SqlConnection(_connectionString);

            string Query = @"select UserID,R.Name as RoleName,
                                    FirstName,LastName,PasswordHash,
                                    Email,ProfileImageURL,IsActive from Users as U
                                    inner join People as P on U.PersonID = P.PersonID
                                    inner join Roles as R on U.RoleID = R.RoleID
                                    where U.Token = @Token and U.TokenExpiredAt > GETDATE() and U.IsDeleted=0";
            await using SqlCommand cmd = new SqlCommand(Query, conn);

            cmd.Parameters.Add("@Token", SqlDbType.NVarChar,100).Value = Token;
            try
            {
                await conn.OpenAsync();
                using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        User = new UserEntity()
                        {
                            UserID = Convert.ToInt32(reader["UserID"]),
                            RoleName = reader["RoleName"].ToString(),
                            FirstName = reader["FirstName"].ToString(),
                            LastName = reader["LastName"].ToString(),
                            PasswordHash = reader["PasswordHash"].ToString(),
                            Email = reader["Email"].ToString(),
                            ProfileImageURL = reader["ProfileImageURL"].ToString(),
                            IsActive = Convert.ToBoolean(reader["IsActive"])
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                return null;
            }
            return User;
        }

        public  async Task<bool> UpdateUser(int UserID, string FirstName, string LastName, string Email, string ImageProfileURL)
        {
            string Query = @"update People
                                set FirstName=@NewFirstName,
                                LastName=@NewLastName,
                                Email=@NewEmail,
                                ProfileImageURL=@NewProfileImageURL
                                from People
                                inner join Users on  Users.PersonID=People.PersonID
                            where Users.UserID=@UserID;";

            using (SqlConnection conn = new SqlConnection(_connectionString))

            using (SqlCommand cmd = new SqlCommand(Query, conn))
            {
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
                cmd.Parameters.Add("@NewFirstName", SqlDbType.NVarChar, 100).Value = FirstName;
                cmd.Parameters.Add("@NewLastName", SqlDbType.NVarChar, 100).Value = LastName;
                cmd.Parameters.Add("@NewEmail", SqlDbType.NVarChar, 100).Value = Email;
                cmd.Parameters.Add("@NewProfileImageURL", SqlDbType.NVarChar, -1).Value = ImageProfileURL;

                try
                {
                    await conn.OpenAsync();
                    int rowsAffected = await cmd.ExecuteNonQueryAsync();
                    if (rowsAffected > 0)
                    {
                       return true;
                    }else
                    {
                        return false;
                    }
                   
                }
                catch (Exception ex)
                {
                    return false;
                }
            }

        }

        public async Task<bool> DeleteUser(int UserID)
        {

            string Query = @"Begin TransAction
                                 update Users
                                    set IsDeleted=1
                                    from Users
                                    inner join People on People.PersonID=Users.PersonID
                                    where Users.UserID=@UserID Users.IsDeleted=0
                            
                                    update People
                                    set IsDeleted=1
                                    from People
                                    inner join Users on Users.PersonID=People.PersonID
                                    where Users.UserID=@UserID and People.IsDeleted=0
                            Commet TransAction";

           await using SqlConnection conn = new SqlConnection(_connectionString);

            await using SqlCommand cmd = new SqlCommand(Query, conn);
            
                cmd.Parameters.AddWithValue("@UserID", UserID);

                try
                {
                    await conn.OpenAsync();
                    int rowsAffected = await cmd.ExecuteNonQueryAsync();

                    if (rowsAffected > 0)
                    {
                      return true;
                    }
                    else
                    {
                      return false;
                    }
                }
                catch (Exception ex)
                {
                    return false;
                }
        }

        public  async Task<int> AddUser(string FirstName, string LastName, string Email, string Password)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(_connectionString);
                
                    string Query = @"declare @NewID INT;
                                        INSERT INTO People (FirstName, LastName, Email)
                                                                VALUES (@FirstName, @LastName, @Email);
                                                            SELECT SCOPE_IDENTITY();

                                        set @NewID = SCOPE_IDENTITY();

                                        insert into Users(PasswordHash,PersonID)
                                        values(@PasswordHash,@NewID);";

               await using SqlCommand cmd = new SqlCommand(Query, conn);
                    
                        cmd.Parameters.Add("@FirstName", SqlDbType.NVarChar, 100).Value = FirstName;
                        cmd.Parameters.Add("@LastName", SqlDbType.NVarChar, 100).Value = LastName;
                        cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = Email;
                        cmd.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 500).Value = Password;

                        await conn.OpenAsync();
                        object Result = await cmd.ExecuteScalarAsync();

                        if (Result != null)
                        {
                            int NewPersonID = Convert.ToInt32(Result);
                            return NewPersonID;
                        }
                        else
                        {
                            return -1;
                        }
            }
            catch (Exception ex) // أي Exception عام
            {
                return 0;
            }
        }

        public async Task<bool> ChangePassword(int UserID,string NewPassword)
        {
            await using SqlConnection conn = new SqlConnection(_connectionString);

            string Query = @"Update Users
                                set PasswordHash=@NewPasswordHash
                           where UserID=@UserID and IsDeleted=0";
            await conn.OpenAsync();

            await using SqlCommand cmd= new SqlCommand(Query, conn);
            cmd.Parameters.Add("@UserID",SqlDbType.Int).Value=UserID;
            cmd.Parameters.Add("@NewPasswordHash",SqlDbType.NVarChar,500).Value = NewPassword;

            int RowsAffected =await cmd.ExecuteNonQueryAsync();

            if (RowsAffected > 0)
            {
                return true;
            }else
            {
                return false;
            }
        }

       public  async Task<bool> SendOTP(int UserID,string Email,string OTPCode)
        {
            await using SqlConnection conn = new SqlConnection(_connectionString);

            string Query = @"insert into OTPCodes(Code,Email)
                                values(@OTPCode,@Email)";

            await using SqlCommand cmd = new SqlCommand(Query, conn);
            cmd.Parameters.Add("@OTPCode",SqlDbType.NVarChar,20).Value = OTPCode;
            cmd.Parameters.Add("@Email",SqlDbType.NVarChar,500).Value=Email;

            await conn.OpenAsync();

            int RowsAffected = await cmd.ExecuteNonQueryAsync();

            if (RowsAffected > 0)
            {
                return true;
            }else { return false;}

        }
    }
}
