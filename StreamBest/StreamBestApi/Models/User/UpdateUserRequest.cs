namespace StreamBestApi.Models.User
{
    public class UpdateUserRequest
    {
       public int UserID { get; set; }
       public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; } 
        public string ImageProfileURL { get; set; } 
        public string Token { get; set; }
    }
}
