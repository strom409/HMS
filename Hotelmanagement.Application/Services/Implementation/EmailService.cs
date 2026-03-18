using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using System.Net.Mail;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using Hotelmanagement.Application.DTOs;
using Hotelmanagement.Domain.Repositories;
using Hotelmanagement.Application.Services.Interface;
using Hotelmanagement.Domain.Entities.Users;

namespace Hotelmanagement.Application.Services.Implementation
{
    public class EmailService: IEmailService
    {
        private readonly IConfiguration config;
        private readonly EmailSettings emailSettings;
        private readonly IGenericRepository<EmailVerification> emailVerifyRepository;

        public EmailService(IConfiguration configuration
            , IOptions<EmailSettings> emailSettings
            , IGenericRepository<EmailVerification> emailVerifyRepository)
        {
            this.emailSettings = emailSettings.Value;
            this.emailVerifyRepository = emailVerifyRepository;
            config = configuration;
        }

        #region Send email
        /// <summary>
        /// This function is used to send email
        /// </summary>
        /// <param name="Subject"></param>
        /// <param name="Body"></param>
        /// <param name="ToEmail"></param>
        /// <returns></returns>
        public async Task<bool> SendMail(string Subject, string Body, string ToEmail)
        {
            try
            {
                if (!string.IsNullOrEmpty(ToEmail))
                {
                    if (Convert.ToInt32(emailSettings.DeploymentMode.IsLive.ToString()) == 0) // 0 => Test Mode
                    {
                        ToEmail = emailSettings.DeploymentMode.ToEmailAddress.ToString();
                    }
                    // Set the TLS version if needed
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;

                    using var smtpClient = new SmtpClient()
                    {
                        Host = emailSettings.EmailSend.Host,
                        Port = emailSettings.EmailSend.Port,
                        EnableSsl = emailSettings.EmailSend.EnableSsl, // Enable SSL/TLS encryption
                        Credentials = new NetworkCredential(emailSettings.EmailSend.UserName, emailSettings.EmailSend.Pass)
                    };

                    // (Optional) Override the certificate validation callback if using self-signed certificates
                    ServicePointManager.ServerCertificateValidationCallback =
                        (s, cert, chain, sslPolicyErrors) => true;

                    var mailMessage = new MailMessage
                    {
                        From = new MailAddress(emailSettings.EmailSend.FromEmail),
                        Subject = Subject,
                        Body = Body,
                        BodyEncoding = Encoding.UTF8,
                        IsBodyHtml = true
                    };

                    mailMessage.To.Add(ToEmail);
#if !DEBUG
                await smtpClient.SendMailAsync(mailMessage);
#endif

                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// This function is used to send email for new user added
        /// Send temp password with email
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public async Task SendNewUserMail(User user, string password)
        {
            try
            {
                // Load the email template
                string templatePath = "wwwroot/emailTemplate/NewUserTemplate.html";
                string emailTemplate = await File.ReadAllTextAsync(templatePath);

                // Replace the merge fields with actual data
                string emailBody = emailTemplate
                    .Replace("{{UserName}}", user.FirstName + " " + user.LastName)
                    .Replace("{{Email}}", user.EmailAddress)
                    .Replace("{{TempPassword}}", password);

                var subject = "New User Added";
                await SendMail(user.EmailAddress, subject, emailBody);
            }
            catch (Exception)
            {
                //throw;
            }
        }

        /// <summary>
        /// This function used to email for account locked
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public async Task SendLockoutEmail(User user)
        {
            try
            {
                var resetToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));  // Generate a secure reset token                
                string subject = "Your Account is Locked";

                var resetLink = $"{config["ResetPasswordUrl"]}?token={resetToken}";
                string body = $"Your account has been locked due to multiple failed login attempts. Please reset your password to unlock your account: <a href='{resetLink}'>Reset Password</a>";

                await SendMail(user.EmailAddress, subject, body);
            }
            catch (Exception)
            {
                // throw;
            }
        }

        /// <summary>
        /// This function is used to send email verification OTP
        /// </summary>
        /// <param name="UserId"></param>
        /// <param name="toEmailAddress"></param>
        /// <returns></returns>
        public async Task SendVerificationEmailAsync(int UserId, string toEmailAddress)
        {
            try
            {
                if (Convert.ToInt32(emailSettings.DeploymentMode.IsLive.ToString()) == 0) // 0 => Test Mode
                {
                    toEmailAddress = emailSettings.DeploymentMode.ToEmailAddress.ToString();
                }

                var otp = GenerateOtp();
                var expiryDuration = config["OtpValidityInMinutes"] != null ? Convert.ToInt32(config["OtpValidityInMinutes"]) : 15;

                // Store OTP and expiry time
                await emailVerifyRepository.AddAsync(new EmailVerification
                {
                    UserId = UserId,
                    VerificationCode = otp,
                    CreatedDate = DateTime.Now,
                    Duration = expiryDuration,

                    Verified = false,
                    IsDeleted = false,
                });

                var subject = "Your OTP Code";
                var body = $"Your OTP code is: {otp}. This code is valid for {expiryDuration} minutes.";
                await SendMail(toEmailAddress, subject, body);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        }

        /// <summary>
        /// This function used to generate OTP dynamically
        /// </summary>
        /// <returns></returns>
        private static string GenerateOtp()
        {
            var random = new Random();
            return random.Next(100000, 999999).ToString("D6"); ;
        }

        #endregion
    }
}
