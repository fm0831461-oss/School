namespace school.DTOs.Auth
{
    public class LoginDto
    {
        public string Phone { get; set; }
        public string Password { get; set; } // if you don’t have password yet we’ll adjust later
    }
}