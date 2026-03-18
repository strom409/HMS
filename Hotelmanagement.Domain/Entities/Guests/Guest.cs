using System.ComponentModel.DataAnnotations;
using Hotelmanagement.Domain.Entities.Reservations;

namespace Hotelmanagement.Domain.Entities.Guests
{
    public sealed class Guest : BaseEntity
    {
        [Required]
        public string FullName { get; set; } = null!;
        [Required]
        public string Email { get; set; } = null!;
        [Required]
        public string Phone { get; set; } = null!;
        public string? IdentityDocument { get; set; }   // Passport/ID Number

        // Navigation property: One guest can have many reservations
        public List<Reservation> Reservations { get; set; } = new();
    }
}
