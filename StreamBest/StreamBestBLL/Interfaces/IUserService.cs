using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StreamBestBAL.Services;
using StreamBestDAL.Entities;

namespace StreamBestBLL.Interfaces
{
    public interface IUserService
    {
       Task<bool> UpdateUser(int PersonID, string FirstName, string LastName, string Email, string ImageProfileURL);
       Task<int> AddUser(string FirstName, string LastName, string Email, string Password);
       Task<bool> DeleteUser(int UserID);

       Task<UserEntity> GetUser(string Email);
       Task<UserEntity> GetUserByToken(string Token);
       Task<bool> ChangePassword(int UserID,string NewPassord);
       Task<bool> SendOTP(int UserID,string Email);
       Task<string> GenerateSecure6DigitCode();
       Task<bool> SendEmailAsync(string toEmail, string OTPCode);
    }
}
