using Hotelmanagement.Application.DTOs.Auth;
using Hotelmanagement.Application.Services.Interface;
using Hotelmanagement.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Hotelmanagement.Controllers
{
    /// <summary>
    /// This controller is responsible for handling authentication-related operations such as user registration, login, password reset, email verification, and password change. It provides endpoints for these operations and interacts with the IAuthService to perform the necessary business logic.
    /// The controller also includes error handling and logging to ensure that any issues are properly recorded and can be addressed.
    /// </summary>
    /// <param name="logger"></param>
    /// <param name="authService"></param>
    [Route("api/[controller]")]
    [Produces("application/json")]
    [ApiController]
    public sealed class AuthController(
        ILogger<AuthController> logger,
        IAuthService authService) : BaseController
    {
        private readonly ILogger<AuthController> _logger = logger;
        private readonly IAuthService authService = authService;

        /// <summary>
        /// This endpoint used for user registration and this will create new user account with email verification OTP
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] RegisterDto model)
        {
            try
            {
                if (model == null) throw new ArgumentNullException(nameof(model), "Request cannot be null.");
                
                var result = await authService.RegisterUserAsync(model);
                if (result.Success)
                {
                    return Ok(result);
                }

                return BadRequest(result.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Something went wrong {FunctionName}: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// This endpoint used for user login and this will generate access token and refresh token for valid user and also return user details
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginDto model)
        {
            try
            {
                if (model == null)
                    throw new ArgumentNullException(nameof(model), "Request cannot be null.");

                string ipAddress = GetIpAddress(HttpContext);
                var result = await authService.LoginUserAsync(model.UserName, model.Password, ipAddress);
                if (result.Success) return Ok(result);
                else if (result.Message == APIMessage.InvalidUserNamePassword || result.Message == APIMessage.AccountNotExist)
                    return Unauthorized(result.Message);
                else return BadRequest(result.Message);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Something went wrong {FunctionName}: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// This Endpoint used to request reset password and this will generate reset token and send email to user with reset password instructions
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost("forget-password")]
        [AllowAnonymous]
        public async Task<IActionResult> RequestPasswordReset([FromBody] ResetRequestDto model)
        {
            try
            {
                var result = await authService.GenerateResetTokenAsync(model.Email);
                if (result.Success) return Ok(result);
                else return BadRequest(result.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Something went wrong {FunctionName}: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// This endpoint used to reset password with reset token and this will validate the reset token and if valid then reset the password for user
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost("reset-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto model)
        {
            try
            {
                var result = await authService.ResetPasswordWithTokenAsync(model);
                if (result.Success) return Ok(result);
                else return BadRequest(result.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Something went wrong {FunctionName}: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// This endpoint used to verify email confirmation OTP and this will validate the OTP for email verification and if valid then mark email as verified for user
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost("verify-email-confirmation")]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpDto model)
        {
            try
            {
                var result = await authService.VerifyOtp(model);
                if (result.Success) return Ok(result);
                else return BadRequest(result.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Something went wrong {FunctionName}: {ex.Message}");
                throw;
            }
        }
        /// <summary>
        /// this endpoint used to send email verification OTP and this will generate new OTP and send email to user with new OTP for email verification
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost("resend-verification-email")]
        public async Task<IActionResult> ResendVerificationEmail([FromBody] ResendVerificationEmailDto model)
        {
            try
            {
                var result = await authService.ResendVerificationEmail(model);
                if (result.Success) return Ok(result);
                else return BadRequest(result.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Something went wrong {FunctionName}: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// This endpoint used to change password for logged in user and this will validate the old password and if valid then change the password for user with new password
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost("change-password")]
        [Authorize(policy: "AllRoles")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto model)
        {
            try
            {
                if (model.OldPassword == model.NewPassword)
                {
                    return BadRequest("The new password must be different from the old password.");
                }

                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim == null) return Unauthorized();

                int claimUser = int.Parse(userIdClaim.Value); // Assuming userId is an integer
                var result = await authService.ChangePassword(model, claimUser);
                if (result.Success) return Ok(result);
                else return BadRequest(result.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Something went wrong {FunctionName}: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Private function to get IP address of the client from HttpContext, it first checks for the "X-Forwarded-For" header (used when behind a proxy) and if not found, it falls back to the remote IP address of the connection.
        /// </summary>
        /// <param name="httpContext"></param>
        /// <returns></returns>
        private static string GetIpAddress(HttpContext httpContext)
        {
            var ip = httpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault();
            if (string.IsNullOrEmpty(ip))
            {
                ip = httpContext.Connection.RemoteIpAddress?.ToString();
            }
#pragma warning disable CS8603 // Possible null reference return.
            return ip;
#pragma warning restore CS8603 // Possible null reference return.
        }
    }
}
