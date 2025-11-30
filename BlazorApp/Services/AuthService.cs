// BlazorApp/Services/AuthService.cs

using BlazorApp.Models;

namespace BlazorApp.Services
{
    public class AuthService : IAuthService
    {
        // Static User Data
        private static List<User> StaticUsers = new List<User>
        {
           
            new User
            {
                Username = "abdallah",
                Password = "123",
                Email = "hendawi2003@gmail.com",
                IsOtpEnabled = true,
                IsActive = true
            },
          
          
            
            new User
            {
                Username = "ahmed",
                Password = "123",
                Email = "ahmed@gmail.com",
                IsOtpEnabled = false,
                IsActive = true,
            }
        };

        public User? ValidateCredentials(string usernameOrEmail, string password)
        {
            var user = StaticUsers.FirstOrDefault(u =>
                u.Username.Equals(usernameOrEmail, StringComparison.OrdinalIgnoreCase) ||
                u.Email.Equals(usernameOrEmail, StringComparison.OrdinalIgnoreCase));

         
            if (user == null || user.Password != password || !user.IsActive)
            {
                return null;
            }

            return user;
        }

        public bool ValidateOtp(User user, string otp)
        {
          
            return user.IsOtpEnabled && user.StaticOtp == otp;
        }
    }
}