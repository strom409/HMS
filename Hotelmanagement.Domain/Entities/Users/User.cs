using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hotelmanagement.Domain.Entities.Users;

public partial class User : BaseEntity
{
    [StringLength(50)]
    public string FirstName { get; set; } = null!;
    [StringLength(150)]
    public string LastName { get; set; } = null!;
    [StringLength(100)]
    [EmailAddress]
    public string EmailAddress { get; set; } = null!;
    public string? ContactNumber { get; set; }

    public int UserRole { get; set; }
    [StringLength(255)]
    public string PasswordSalt { get; set; } = null!;
    [StringLength(255)]
    public string PasswordHash { get; set; } = null!;

    [StringLength(300)]
    public string? ThumbPic { get; set; }

    [StringLength(300)]
    public string? ProfilePic { get; set; }

    public bool? IsActive { get; set; }
    public bool? IsVerified { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LastLogInDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LastPasswordChangeDate { get; set; }
    public string? ResetToken { get; set; }
    public DateTime? ResetTokenExpires { get; set; }
    public int? FailedLoginAttempts { get; set; }
    public bool? IsLockedOut { get; set; } = false;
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
