using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StreamBestDAL.Entities;
namespace StreamBestDAL.Interfaces
{
    public interface IUserRepositiry
    {
        public UserEntity Get(int ID);
        public bool Add(UserEntity userDTOResponse);
        public bool Update();
        public bool Delete(int ID);
    }
}
