// BlazorApp/Models/User.cs

namespace BlazorApp.Models
{
    public class User
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsOtpEnabled { get; set; } // Indicates if OTP is required [cite: 10]
        public string StaticOtp { get; set; } = string.Empty; // Predefined OTP value [cite: 11]
        public bool IsActive { get; set; } // Indicates if the account is active [cite: 11]
    }
}