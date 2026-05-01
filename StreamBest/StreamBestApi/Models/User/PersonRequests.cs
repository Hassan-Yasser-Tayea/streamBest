namespace StreamBestApi.Models
{
    public class AddNewPerson
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }

        public AddNewPerson(string FirstName, string LastName, string Email)
        {
            this.FirstName = FirstName;
            this.LastName = LastName;
            this.Email = Email;
        }
    }

    public class UpdatePerson
    {
        public int PersonID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string ImageProfileURL { get; set; }

        public UpdatePerson(int PersonID, string FirstName, string LastName, string Email, string ImageProfileURL)
        {
            this.PersonID = PersonID;
            this.FirstName = FirstName;
            this.LastName = LastName;
            this.Email = Email;
            this.ImageProfileURL = ImageProfileURL;
        }
    }
}
