// BlazorApp/Services/IAuthService.cs

using BlazorApp.Models;

namespace BlazorApp.Services
{
    public interface IAuthService
    {
       
        User? ValidateCredentials(string usernameOrEmail, string password);

      
        bool ValidateOtp(User user, string otp);
    }
}