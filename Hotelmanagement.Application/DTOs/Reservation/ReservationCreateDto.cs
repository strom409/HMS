namespace Hotelmanagement.Application.DTOs.Reservation
{
    public sealed class ReservationCreateDto
    {
        public int GuestId { get; set; }
        public int RoomId { get; set; }
        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }
        public decimal ExpectedTotal { get; set; }
    }
}
