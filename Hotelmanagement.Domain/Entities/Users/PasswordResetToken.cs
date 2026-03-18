using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hotelmanagement.Domain.Entities.Users
{
    public class PasswordResetToken
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TokenId { get; set; }

        /// <summary>
        /// Foreign key to the Users table (BIGINT NOT NULL).
        /// </summary>
        [Required]
        public int UserId { get; set; }

        /// <summary>
        /// The actual cryptographic token string (NVARCHAR(200) NOT NULL).
        /// </summary>
        [Required]
        [MaxLength(200)]
        public string Token { get; set; } = null!;

        /// <summary>
        /// The date and time when the token expires (DATETIME NOT NULL).
        /// </summary>
        [Required]
        public DateTime ExpiryDate { get; set; }

        /// <summary>
        /// Flag indicating if the token has been consumed (BIT DEFAULT 0).
        /// </summary>
        public bool IsUsed { get; set; } = false;

        // --- Navigation Property ---

        /// <summary>
        /// The user associated with this password reset token.
        /// Corresponds to the FOREIGN KEY (UserId) REFERENCES Users(ID).
        /// </summary>
        [ForeignKey("UserId")]
        public virtual User User { get; set; } = null!; // Assuming your User entity is named 'User'

    }
}
