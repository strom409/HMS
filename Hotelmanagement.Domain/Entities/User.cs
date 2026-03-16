using System.ComponentModel.DataAnnotations.Schema;

namespace Hotelmanagement.Domain.Entities;

public partial class User : BaseEntity
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string EmailAddress { get; set; } = null!;
    public string? ContactNumber { get; set; }

    public int UserRole { get; set; }
    public string PasswordSalt { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;

    public bool? IsActive { get; set; }
    public bool? IsVerified { get; set; }
    public DateTime? LastPasswordChangeDate { get; set; }
    public string? ResetToken { get; set; }
    public DateTime? ResetTokenExpires { get; set; }
    public int? FailedLoginAttempts { get; set; }
    public bool? IsLockedOut { get; set; } = false;
    public string? ProfilePic { get; set; }
    public bool? TwoFactorEnabled { get; set; }

    [NotMapped]
    public string UserName
    {
        get
        {
            return $"{FirstName} {LastName}";
        }
    }


    public virtual ICollection<EmailVerification> EmailVerificationCreatedByNavigations { get; set; } = new List<EmailVerification>();
    public virtual ICollection<EmailVerification> EmailVerificationUsers { get; set; } = new List<EmailVerification>();
    public virtual ICollection<UsersDetail> UsersDetailCreatedByNavigations { get; set; } = new List<UsersDetail>();
    public virtual UsersDetail UsersDetails { get; set; } = null!;
    public virtual UserRole UserRoleType { get; set; } = null!;

}
