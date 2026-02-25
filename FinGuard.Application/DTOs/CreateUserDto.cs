namespace FinGuard.Application.DTOs
{
    public class CreateUserDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; } // Hashlenmemiş ham şifre
        //public string CustomerNumber { get; set; } //randomlayacağız
    }
}
