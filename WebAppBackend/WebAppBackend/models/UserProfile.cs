namespace WebAppBackend.models
{
    public class UserProfile
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty; 
        public string LastName { get; set; } = string.Empty; 
        public string Email { get; set; } = string.Empty; 
        public string Phone { get; set; } = string.Empty; 
        public string ProfileBase64 { get; set; } = string.Empty; 
        public DateTime BirthDay { get; set; } 
        public string Occupation { get; set; } = string.Empty; 
        public string Sex { get; set; } = string.Empty; 
    }
}
