namespace AracKiralamaPortaliAPI.DTOs.Auth
{
    public class ProfileUpdateDto
    {
        public string  FirstName   { get; set; } = string.Empty;
        public string  LastName    { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? Address     { get; set; }
    }
}
