using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using StreamBestDAL.Entities;
using StreamBestDAL.Repositeries;
using System.Net;
using System.Net.Mail;
using StreamBestBLL.Interfaces;
using StreamBestDAL;
using StreamBestBLL.Services;

namespace StreamBestBAL.Services
{
    public class UserService : PersonService,IUserService
    {
        private readonly UserRepositry _userRepositiry;
        private readonly UserAuthRepository _userAuthRepository;

        public UserService(string connectionString)
        {
            _userRepositiry = new UserRepositry(connectionString);
            _userAuthRepository = new UserAuthRepository(connectionString);
        }

        public  async Task<bool> UpdateUser(int PersonID, string FirstName, string LastName, string Email, string ImageProfileURL)
        {
            return await _userRepositiry.UpdateUser(PersonID, FirstName, LastName, Email, ImageProfileURL);
        }
        public  async Task<int> AddUser(string FirstName, string LastName, string Email, string Password)
        {
            return  await _userRepositiry.AddUser(FirstName, LastName, Email,Password);
        }
        public async Task<bool> DeleteUser(int UserID)
        {
            return await _userRepositiry.DeleteUser(UserID);
        }
        public async Task<UserEntity> GetUser(string Email )
        {
            UserEntity UserEntity = await _userRepositiry.GetUser(Email);
            if(UserEntity != null)
            {
                return UserEntity;
            }else
            {
                return null;
            }
        }
        public async Task<UserEntity> GetUserByToken(string Token)
        {
            UserEntity User= await _userRepositiry.GetUserByToken(Token);
            if(User != null)
            {
                return User;
            }else
            {
                return null;
            }
        }
        public  async Task<bool> ChangePassword(int UserID,string NewPassord)
        {
            string NewPasswordHash = GeneralService.GetHashPassword(NewPassord);
            return await _userRepositiry.ChangePassword(UserID,NewPasswordHash);
        }

        public  async Task<bool> SendOTP(int UserID,string Email)
        {
            string OTPCode =await GenerateSecure6DigitCode();

            if(await SendEmailAsync(Email,OTPCode))
            {
                   return await _userRepositiry.SendOTP(UserID,Email,OTPCode);
            }else
            {
                return false;
            }
        }
        public  async Task<string> GenerateSecure6DigitCode()
        {
            using (var rng = RandomNumberGenerator.Create())
            {
                byte[] bytes = new byte[4];
                rng.GetBytes(bytes);

                int Code = BitConverter.ToInt32(bytes, 0) & 0X7FFFFFFF;

                Code = Code % 10000000;
                
                return Code.ToString("D6");
            }
        }

        public async Task<bool> SendEmailAsync(string toEmail,string OTPCode)
        {
            try
            {
                string Subject = "Recover Your Account";
                string Body = "Use This OTP Code To Reset Your Password " + OTPCode;
                string fromEmail = "hassanyasser2023@gmail.com";
                string fromPassword = "lmbh tztu qsuu dhqp";

                MailMessage message = new MailMessage();
                message.From = new MailAddress(fromEmail, "StreamBest");
                message.To.Add(new MailAddress(toEmail));
                message.Subject = Subject;
                message.Body = Body;
                message.IsBodyHtml = true; 

                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.EnableSsl = true;
                smtp.Credentials = new NetworkCredential(fromEmail, fromPassword);

                await smtp.SendMailAsync(message);

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}
