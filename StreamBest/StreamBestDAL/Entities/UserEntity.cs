using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StreamBestDAL.Entities
{
    public class UserEntity : PersonEntity
    {
        public int UserID { get; set; } 
        public string RoleName { get; set; }
        public string PasswordHash { get; set; }
        public string Token { get; set; }
        public bool IsActive { get; set; }
    }
}
