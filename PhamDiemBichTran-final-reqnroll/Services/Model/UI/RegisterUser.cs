namespace Services.Model.UI
{
    public class RegisterUser
    {
        public string TestType { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Gender { get; set; }
        public string Mobile { get; set; }
        public string BirthDay { get; set; }
        public string BirthMonth { get; set; }
        public string BirthYear { get; set; }
        public string Address { get; set; }
        public string State { get; set; }
        public string City { get; set; }

        public List<string> Subject { get; set; } = new List<string>();
        public List<string> Hobbies { get; set; } = new List<string>();

        public string Picture { get; set; }
    }
}