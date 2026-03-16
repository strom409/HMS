using Hotelmanagement.Application.DTOs;
using Hotelmanagement.Application.DTOs.Auth;

namespace Hotelmanagement.Application.Services.Interface
{
    public interface IAuthService
    {
        Task<ResponseWrapper<object>> RegisterUserAsync(RegisterDto model);
        Task<ResponseWrapper<object>> LoginUserAsync(string email, string password, string ipAddress);
        Task<ResponseWrapper<object>> GenerateResetTokenAsync(string username);
        Task<ResponseWrapper<object>> ResetPasswordWithTokenAsync(ResetPasswordDto model);
        Task<ResponseWrapper<object>> ChangePassword(ChangePasswordDto userModel, int UserId);
        Task<ResponseWrapper<object>> VerifyOtp(VerifyOtpDto model);
        Task<ResponseWrapper<object>> ResendVerificationEmail(ResendVerificationEmailDto model);
    }
}
