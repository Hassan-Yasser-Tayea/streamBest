using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StreamBestApi.DTOs.Responses;
using Services= StreamBestBAL.Services;
using StreamBestBAL.Services;
using StreamBestDAL.Entities;
using StreamBestApi.Models;
using StreamBestApi.Models.User;
using StreamBestBLL.Services;
namespace StreamBestApi.Controllers
{
    [Route("api/V1/User")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly UserService _userService;
        private readonly UserAuthService _userAuthService;
        public UserController(IConfiguration configuration) {
            string connectionString = configuration.GetConnectionString("DefaultConnection");
            _userService = new UserService(connectionString);
           _userAuthService = new UserAuthService(connectionString);
        }
        [HttpPut("SendOTP")]
        public async Task<ActionResult> SendOTP(string Email)
        {
            UserEntity User = await _userService.GetUser(Email);
            if (User == null)
            {
                return NotFound(new Response { Message = "User Not Found" });

            } else if (User != null && User.IsActive == true)
            {
                await _userService.SendOTP(User.ID,User.Email);
                return Ok(new Response { Message = "OTP Send Successfully" });
            } else
            {
                return BadRequest(new Response { Message = "Something Was Wrong" });
            }
        }
        [HttpGet("${Token}")]
        public async Task<ActionResult> GetUser(string Token)
        {
            return Ok(Token);
        }
        [HttpPost]
        public async Task<ActionResult> AddUser(CreateUserRequest Request)
        {
           var result = await _userService.AddUser(Request.FirstName,Request.LastName,Request.Email,Request.Password);
            if (result > 0)
            {
                   return Ok(new Response() { Message="User Added Successfully",Success=true} );
            }else
            {
                return BadRequest(new Response() {Message="Failed To Add Users" });
            }
        }
        [HttpPut]
        public async Task<ActionResult> UpdateUser(UpdateUserRequest Request)
        {
            var User = await _userService.GetUserByToken(Request.Token);
            if (User == null)
            {
                return NotFound(new Response { Message = "Account Not Found" });
            }
            else if (User.IsActive == true)
            {
                bool IsUpdated = 
                    await _userService.UpdateUser (
                        Request.UserID,Request.FirstName,
                        Request.LastName, Request.Email,
                        Request.ImageProfileURL);

                if (IsUpdated)
                {
                    return Ok(new Response { Message = "User Updated Successfully", Success = true });
                }
                else
                {
                    return BadRequest(new Response { Message = "Failed To Updated User" });
                }
            }
            else
            {
                return BadRequest(new Response { Message = "Somthing Was Wrong" });
            }
        }
        [HttpPost("Login")]
        public async Task<ActionResult> Login(LoginRequest Request)
        {
            UserEntity UserData = await _userService.GetUser(Request.Email);
            if (UserData == null)
            {
                return NotFound(new Response() { Message = "User Not Found" });
            }else
            {
                UserEntity LoginedUser = await _userAuthService.Login(UserData, Request.Password);
                
                if (UserData != null && UserData.IsActive == true)
                {
                    LoginResponse Response = new LoginResponse()
                    {
                        UserID = LoginedUser.UserID,
                        FullName = LoginedUser.FirstName + ' ' + UserData.LastName,
                        Email = LoginedUser.Email,
                        Role = LoginedUser.RoleName,
                        Token = LoginedUser.Token,
                    };
                    return Ok(new Response() { Message = "User Logined Succcessfully", Success = true, Data = Response });
                }
                else
                {
                    return BadRequest(new Response() { Message = "Somthing Was Worng" });
                }
            }
        }
        [HttpPut("ChangePassword")]
        public async Task<ActionResult> ChangePassowrd(ChangePasswordRequest Request)
        {
            UserEntity User = await _userService.GetUser(Request.Email);
            string OldPasswordHash = GeneralService.GetHashPassword(Request.OldPassword);

            if (User == null)
            {
                return NotFound(new Response{ Message = "Account Not Found"});
            }
            else if (User.IsActive == false)
            {
                return BadRequest(new Response{ Message = "Account Is Not Active" });
            }
            else if (User.IsActive == true && User.PasswordHash == OldPasswordHash)
                {
                    bool IsDeleted = await _userService.ChangePassword(User.UserID,Request.NewPassword);
                    if (IsDeleted)
                    {
                        return Ok(new Response{ Message = "Password Changed Successfully", Success = true });
                    }
                    else
                    {
                        return BadRequest(new Response { Message = "Failed To Change Password" });
                    }
                }
            else if(User.PasswordHash != OldPasswordHash)
            {
               return NotFound(new { Message = "InValid Email Or Password"});
            }
            else
            {
               return BadRequest(new Response { Message = "Something Was Wrong" });
            }
        }
    }
}