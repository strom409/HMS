using System.ComponentModel.DataAnnotations;

namespace Hotelmanagement.Domain.Entities
{
    public sealed class Guest
    {
        public int Id { get; set; }

        [Required]
        public string FullName { get; set; } = null!;

        public string? Email { get; set; }

        public string? Phone { get; set; }

        public ICollection<Reservation>? Reservations { get; set; }
    }
}
