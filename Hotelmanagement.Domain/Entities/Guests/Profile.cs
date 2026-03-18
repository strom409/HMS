using Hotelmanagement.Domain.Entities.Reservations;
using Hotelmanagement.Domain.Enums;

namespace Hotelmanagement.Domain.Entities.Guests
{
    public class Profile : BaseEntity
    {
        public ProfileType Type { get; set; }

        public string Name { get; set; } = null!;
        public string? Email { get; set; }
        public string? Phone { get; set; }

        public string? TaxIdentificationNumber { get; set; } // GST/VAT

        // ✅ Credit Management (City Ledger)
        public bool HasCreditLimit { get; set; }
        public decimal ApprovedCreditAmount { get; set; }
        public decimal CurrentBalance { get; set; }

        // Navigation
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}
