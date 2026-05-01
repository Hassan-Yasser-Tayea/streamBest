using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StreamBestDAL.Entities
{
    public class PersonEntity
    {
        public int ID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string ProfileImageURL { get; set; }
        public PersonEntity(int iD, string firstName, string lastName, string email, string profileImageURL)
        {
            ID = iD;
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            ProfileImageURL = profileImageURL;
        }
        public PersonEntity() { }
    }
}
