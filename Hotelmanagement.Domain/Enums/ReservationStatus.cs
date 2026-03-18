using System.ComponentModel.DataAnnotations;

namespace Hotelmanagement.Domain.Enums
{
    public enum ReservationStatus
    {
        [Display(Name = "Pending")]
        Pending = 1,    // Booking created but not yet confirmed (e.g., waiting for payment)
        [Display(Name = "Confirmed")]
        Confirmed = 2,  // Room is officially reserved
        [Display(Name = "Checked In")]
        CheckedIn = 3,  // Client has arrived; room is currently occupied
        [Display(Name = "Checked Out")]
        CheckedOut = 4, // Client has left; room is now "Released"
        [Display(Name = "Cancelled")]
        Cancelled = 5,  // Booking was voided
        [Display(Name = "NoShow")]
        NoShow = 6      // Client never arrived
    }
}
