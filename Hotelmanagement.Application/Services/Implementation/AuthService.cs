using Hotelmanagement.Application.DTOs;
using Hotelmanagement.Application.DTOs.Auth;
using Hotelmanagement.Application.Helper;
using Hotelmanagement.Application.Services.Interface;
using Hotelmanagement.Common;
using Hotelmanagement.Domain.Entities.Users;
using Hotelmanagement.Domain.Enums;
using Hotelmanagement.Domain.Repositories;
using Hotelmanagement.Domain.Repositories.Users;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Hotelmanagement.Application.Services.Implementation
{
    public class AuthService(
        IUserRepository userRepository
        , IEmailService emailService
        , IUserPasswordHistoryRepository userPasswordHistoryRepository
        , IGenericRepository<EmailVerification> emailVerifyRepository
        , IConfiguration configuration) : IAuthService
    {
        private readonly IUserRepository _userRepository = userRepository;
        private readonly IEmailService _emailService = emailService;
        private readonly IConfiguration _config = configuration;
        private readonly IUserPasswordHistoryRepository _userPasswordHistoryRepository = userPasswordHistoryRepository;
        private readonly IGenericRepository<EmailVerification> _emailVerifyRepository = emailVerifyRepository;


        /// <summary>
        /// This function used to register new user
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<ResponseWrapper<object>> RegisterUserAsync(RegisterDto model)
        {
            try
            {
                // check email already exist or not
                var IsExist = await _userRepository.GetByEmailAsync(model.Email);
                if (IsExist != null)
                {
                    return new ResponseWrapper<object>(APIMessage.EmailExist);
                }

                // Generate a random salt
                string salt = PasswordUtilities.GenerateSalt();

                // Hash the password
                string hashedPassword = HashPassword(model.Password, salt);

                //user entity object
                var user = new User()
                {
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    EmailAddress = model.Email.ToLower(),
                    ContactNumber = model.ContactNumber,
                    // Store the salt and hashed password
                    PasswordSalt = salt,
                    PasswordHash = hashedPassword,
                    //outer register as a customer
                    UserRole = (int)UserRoleEnum.Customer,
                    CreatedDate = DateTime.Now,
                    LastPasswordChangeDate = DateTime.Now,
                };

                // Begin a transaction
                using var transaction = await _userRepository.BeginTransactionAsync();

                try
                {
                    // Save the user to the database
                    await _userRepository.AddAsync(user);

                    // Save password to maintain password history
                    await _userPasswordHistoryRepository.AddAsync(new UserPasswordHistory
                    {
                        UserId = user.Id,
                        PasswordSalt = salt,
                        PasswordHash = hashedPassword,
                        CreatedDate = DateTime.Now
                    });

                    // commit transaction
                    await transaction.CommitAsync();

                    // send Otp to verify email
                    await _emailService.SendVerificationEmailAsync(user.Id, model.Email);

                    return new ResponseWrapper<object>(null, APIMessage.RegisterSuccess);
                }
                catch
                {
                    // Rollback the transaction if any error occurs
                    await transaction.RollbackAsync();
                    throw;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        /// <summary>
        /// this function is used to authenticate user.
        /// </summary>
        /// <param name="email"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public async Task<ResponseWrapper<object>> LoginUserAsync(string email, string password, string ipAddress)
        {
            try
            {
                // Get the user
                var user = await _userRepository.GetByEmailWithRoleAsync(email);
                if (user != null)
                {
                    // Check if the user is locked out
                    if (user.IsLockedOut == true)
                        return new ResponseWrapper<object>($"Your account is locked.");

                    //check password is valid or expired
                    if (IsPasswordExpired(user))
                        return new ResponseWrapper<object>(APIMessage.PasswordExpired);

                    // Check if the hashed passwords match
                    if (VerifyPassword(user.PasswordHash, password, user.PasswordSalt))
                    {
                        // If successful, reset failed login attempts
                        user.FailedLoginAttempts = 0;
                        user.IsLockedOut = false;
                        await _userRepository.UpdateAsync(user);

                        //save login attempt details
                        //await SaveLoginAttempt(user.Id, ipAddress, true);

                        // Check if the user email is verified or not
                        if (user.IsVerified == false)
                        {
                            return new ResponseWrapper<object>(
                                data: new { isVerified = false }, APIMessage.EmailNotVerified, true);
                        }
                        else
                        {
                            return new ResponseWrapper<object>(
                                data: new
                                {
                                    AccessToken = GenerateJSONWebToken(user),
                                    user.EmailAddress,
                                    UserName = user.FirstName + (string.IsNullOrWhiteSpace(user.LastName) ? "" : " " + user.LastName),
                                    isVerified = true
                                },
                                APIMessage.loginSuccess);
                        }
                    }
                    else
                    {
                        // Increment failed login attempts
                        user.FailedLoginAttempts++;

#pragma warning disable CS8604 // Possible null reference argument.
                        int failedLoginAttemptLimit = int.Parse(_config["LoginSettings:FailedLoginAttemptLimit"]);
#pragma warning restore CS8604 // Possible null reference argument.

                        // Lock the account if the threshold is reached
                        if (user.FailedLoginAttempts >= failedLoginAttemptLimit)
                        {
                            user.IsLockedOut = true;

                            // Send account lock email with a reset password link
                            await _emailService.SendLockoutEmail(user);
                        }
                        await _userRepository.UpdateAsync(user);

                        //save failed login attempt details
                        //await SaveLoginAttempt(user.Id, ipAddress, false);

                        return new ResponseWrapper<object>(APIMessage.InvalidUserNamePassword);
                    }
                }
                else
                {
                    return new ResponseWrapper<object>(APIMessage.AccountNotExist);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// This function used to generate reset token and send email to reset password
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        public async Task<ResponseWrapper<object>> GenerateResetTokenAsync(string username)
        {
            try
            {
                var user = await _userRepository.GetByEmailAsync(username);
                //return if user not found
                if (user == null)
                {
                    return new ResponseWrapper<object>(APIMessage.AccountNotExist);
                }

                var resetToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
                var encodedToken = WebUtility.UrlEncode(resetToken);
                user.ResetToken = resetToken;
                user.ResetTokenExpires = DateTime.Now.AddHours(1);

                //save reset token details
                await _userRepository.UpdateAsync(user);

                //https://your-frontend-url/reset-password?token=RESET_TOKEN&email=USER_EMAIL
                // Send the token to the user's email
                var resetLink = $"{_config["ResetPasswordUrl"]}?token={encodedToken}&email={user.EmailAddress.ToLower()}";
                string body = $"Please reset your password: <a href='{resetLink}'>Reset Password</a>";

                await _emailService.SendMail("Password Reset", body, user.EmailAddress);

                return new ResponseWrapper<object>(data: null, APIMessage.PasswordResetEmailSent, true);
            }
            catch (Exception)
            {
                throw;
            }
        }
        /// <summary>
        /// This function used to reset password using reset token
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<ResponseWrapper<object>> ResetPasswordWithTokenAsync(ResetPasswordDto model)
        {
            try
            {
                if (!await VerifyResetTokenAsync(model.Email, model.ResetToken))
                    return new ResponseWrapper<object>(APIMessage.ResetTokenNotValid);

                var user = await _userRepository.GetByEmailAsync(model.Email);
                //return if user not found
                if (user == null) return new ResponseWrapper<object>(APIMessage.AccountNotExist);

                //check new password match with old password or not
                if (!await IsPasswordValidAsync(user, model.NewPassword))
                    return new ResponseWrapper<object>(APIMessage.NewPasswordWarning);

                //new salt
                string newSalt = PasswordUtilities.GenerateSalt();
                user.PasswordSalt = newSalt;

                //new password hash
                var newPasswordHash = HashPassword(model.NewPassword, newSalt);
                user.PasswordHash = newPasswordHash;
                user.LastPasswordChangeDate = DateTime.Now;

                //reset reset token
                user.ResetToken = string.Empty;
                user.ResetTokenExpires = null;

                // reset lock
                user.FailedLoginAttempts = 0;
                user.IsLockedOut = false;

                //save updated details
                await _userRepository.UpdateAsync(user);

                //Save password to maintain password history
                await _userPasswordHistoryRepository.AddAsync(new UserPasswordHistory
                {
                    UserId = user.Id,
                    PasswordSalt = newSalt,
                    PasswordHash = newPasswordHash,
                    CreatedDate = DateTime.Now
                });

                return new ResponseWrapper<object>(null, APIMessage.PasswordUpdated, true);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Tis function is used to change password
        /// </summary>
        /// <param name="model"></param>
        /// <param name="UserId"></param>
        /// <returns></returns>
        public async Task<ResponseWrapper<object>> ChangePassword(ChangePasswordDto model, int UserId)
        {
            try
            {
                var user = await _userRepository.GetByIdAsync(UserId);
                //return if user not found
                if (user == null) return new ResponseWrapper<object>(APIMessage.RecordNotFound);

                if (!await IsPasswordValidAsync(user, model.NewPassword))
                    return new ResponseWrapper<object>(APIMessage.NewPasswordWarning);

                if (!VerifyPassword(user.PasswordHash, model.OldPassword, user.PasswordSalt))
                    return new ResponseWrapper<object>(APIMessage.OldPasswordMismatch);

                string newSalt = PasswordUtilities.GenerateSalt();
                user.PasswordSalt = newSalt;

                var newPasswordHash = HashPassword(model.NewPassword, newSalt);
                user.PasswordHash = newPasswordHash;
                user.LastPasswordChangeDate = DateTime.Now;

                user.LastUpdatedBy = UserId;
                user.LastUpdatedDate = DateTime.Now;

                //save updated details
                await _userRepository.UpdateAsync(user);

                //Save password to maintain password history
                await _userPasswordHistoryRepository.AddAsync(new UserPasswordHistory
                {
                    UserId = user.Id,
                    PasswordSalt = newSalt,
                    PasswordHash = newPasswordHash,
                    CreatedDate = DateTime.Now
                });

                return new ResponseWrapper<object>(null, APIMessage.PasswordUpdated, true);
            }
            catch (Exception)
            {
                throw;
            }
        }
        /// <summary>
        /// This function used to verify email OTP
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<ResponseWrapper<object>> VerifyOtp(VerifyOtpDto model)
        {
            try
            {
                var user = await _userRepository.GetByEmailAsync(model.Email);
                if (user == null)
                    return new ResponseWrapper<object>(APIMessage.AccountNotExist);
                else
                {
                    var otp = await _emailVerifyRepository.FirstOrDefaultAsync(x => x.UserId == user.Id
                                    && x.Verified == false && x.IsDeleted == false);
                    // orderBy: q => q.OrderByDescending(x => x.CreatedDate));

                    if (otp != null)
                    {
                        if (otp.VerificationCode == model.Otp &&
                            otp.CreatedDate.HasValue &&
                            otp.Duration.HasValue)
                        {
                            DateTime expirationDateTime = otp.CreatedDate.Value.AddMinutes(otp.Duration.Value);

                            // Check if the current UTC time is before or equal to the expiration time
                            if (DateTime.Now <= expirationDateTime)
                            {
                                // OTP is valid, clear the OTP field
                                // otp.IsDeleted = true;
                                otp.Verified = true;
                                await _emailVerifyRepository.UpdateAsync(otp);

                                //update user to set verified
                                user.IsVerified = true;

                                await _userRepository.UpdateAsync(user);

                                return new ResponseWrapper<object>(null, "Otp Verified Successfully!", true);
                            }
                            else
                            {
                                return new ResponseWrapper<object>("OTP expired or not valid!");
                            }
                        }
                    }

                    return new ResponseWrapper<object>("OTP expired or not valid!");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        /// <summary>
        /// Method used to send verification email for reset
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<ResponseWrapper<object>> ResendVerificationEmail(ResendVerificationEmailDto model)
        {
            try
            {
                var user = await _userRepository.GetByEmailAsync(model.Email);
                if (user == null)
                {
                    return new ResponseWrapper<object>(APIMessage.AccountNotExist);
                }
                else
                {
                    //send Otp to verify email
                    await _emailService.SendVerificationEmailAsync(user.Id, model.Email);
                    return new ResponseWrapper<object>(null, "Verification email sent successfully.", true);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        #region private functions

        /// <summary>
        /// this function used to check is reset token is valid
        /// </summary>
        /// <param name="username"></param>
        /// <param name="resetToken"></param>
        /// <returns></returns>
        private async Task<bool> VerifyResetTokenAsync(string username, string resetToken)
        {
            var user = await _userRepository.GetByEmailAsync(username);
            if (user == null || user.ResetToken != resetToken || user.ResetTokenExpires < DateTime.Now)
                return false;

            return true;
        }
        /// <summary>
        /// This method used to check password is valid or not while change password
        /// </summary>
        /// <param name="user"></param>
        /// <param name="newPassword"></param>
        /// <returns></returns>
        private async Task<bool> IsPasswordValidAsync(User user, string newPassword)
        {
            try
            {
                string newSalt = PasswordUtilities.GenerateSalt();
                var passwordHash = HashPassword(newPassword, newSalt);

                // Check if new password matches any of the last 3 passwords
                var lastPasswords = await _userPasswordHistoryRepository.GetLastPasswordsAsync(user.Id, 3);
                foreach (var passwordHistory in lastPasswords)
                {
                    var historySalt = passwordHistory.PasswordSalt;
                    var historyHash = passwordHistory.PasswordHash;

                    if (VerifyPassword(historyHash, newPassword, historySalt))
                    {
                        return false;
                    }
                }

                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// check password valid or expired
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        private bool IsPasswordExpired(User user)
        {
            var passwordValidity = _config["PasswordSettings:PasswordValidityInDays"];
            int validityInDays = Convert.ToInt32(passwordValidity);

            // If LastPasswordChangeDate is null, assume the password is expired.
            if (!user.LastPasswordChangeDate.HasValue)
            {
                return true;
            }

            // Subtract and calculate the days since the last password change.
            var daysSinceLastChange = (DateTime.Now - user.LastPasswordChangeDate.Value).TotalDays;

            return daysSinceLastChange > validityInDays;
        }
        /// <summary>
        /// check password is matched or not
        /// </summary>
        /// <param name="hashedPassword"></param>
        /// <param name="providedPassword"></param>
        /// <param name="salt"></param>
        /// <returns></returns>
        private bool VerifyPassword(string hashedPassword, string providedPassword, string salt)
        {
            string providedHash = HashPassword(providedPassword, salt);
            return hashedPassword == providedHash;
        }
        /// <summary>
        /// Method to hash password with salt and encryption key
        /// </summary>
        /// <param name="password"></param>
        /// <param name="salt"></param>
        /// <returns></returns>
        private string HashPassword(string password, string salt)
        {
            var encryptionKey = _config["PasswordSettings:EncryptionKey"];
#pragma warning disable CS8604 // Possible null reference argument.
            return PasswordUtilities.HashPassword(password, salt, encryptionKey);
#pragma warning restore CS8604 // Possible null reference argument.
        }
        /// <summary>
        /// function to generate jwt Authentication token
        /// </summary>
        /// <param name="userInfo"></param>
        /// <returns></returns>
        private string GenerateJSONWebToken(User userInfo)
        {
            var jwtSettings = _config.GetSection("JWTConfigs");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Secret"]!));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

#pragma warning disable CS8604 // Possible null reference argument.
            var claims = new List<Claim> {
                new Claim(ClaimTypes.NameIdentifier, userInfo.Id.ToString()),
                new Claim(ClaimTypes.Name, userInfo.UserName),
                new Claim(JwtRegisteredClaimNames.Email, userInfo.EmailAddress),
                new Claim(ClaimTypes.Role, userInfo?.UserRoleType?.RoleName),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };
            //// Add custom claim for 'customer' role
            //if (userInfo.UserRoleType != null && userInfo.UserRoleType.RoleName.Equals("customer", StringComparison.CurrentCultureIgnoreCase))
            //{
            //    var cusId = GetCustomerId(userInfo.Id);
            //    claims.Add(new Claim(JwtRegisteredClaimNames.Azp, cusId.ToString()));
            //}

#pragma warning restore CS8604 // Possible null reference argument.
            var token = new JwtSecurityToken(
                        issuer: _config["Jwt:ValidIssuer"],
                        audience: _config["Jwt:ValidAudience"],
                        claims: claims,
                        expires: DateTime.Now.AddMinutes(Convert.ToInt32(_config["Jwt:ExpiryMinutes"])),
                        signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        #endregion
    }
}
