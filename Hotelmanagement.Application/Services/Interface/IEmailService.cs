using Hotelmanagement.Domain.Entities.Users;

namespace Hotelmanagement.Application.Services.Interface
{
    public interface IEmailService
    {
        Task<bool> SendMail(string Subject, string Body, string ToEmail);
        Task SendNewUserMail(User user, string password);
        Task SendLockoutEmail(User user);
        Task SendVerificationEmailAsync(int UserId, string toEmailAddress);
    }
}
