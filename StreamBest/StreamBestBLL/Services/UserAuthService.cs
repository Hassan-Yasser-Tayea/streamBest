using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
using StreamBestDAL.Repositeries;
using StreamBestBLL.Interfaces;
using StreamBestDAL.Entities;
using Serives=StreamBestBAL.Services;
using StreamBestBLL.Services;
namespace StreamBestBAL.Services
{
    public class UserAuthService : IUserAuthService
    {
        private readonly UserAuthRepository _userAuthRepository;
        public UserAuthService(string connectionstring) { 
            _userAuthRepository = new UserAuthRepository(connectionstring);
        }
        public async  Task<UserEntity> Login(UserEntity User,string Password)
        {
                string GeneratedPasswordHash = GeneralService.GetHashPassword(Password);

                string NewToken = GeneralService.GenerateSecureToken();
                if (User.PasswordHash == GeneratedPasswordHash)
                {
                    await UpdateToken(NewToken, User.UserID);
                    User.Token = NewToken;
                }
                return User;
        }
        public bool IsTokenValid(string token)
        {
            return false;
        }

       
        public  async Task<bool> UpdateToken(string NewToken, int UserID)
        {
            return await _userAuthRepository.UpdateToken(NewToken, UserID);
        }
    }
}
