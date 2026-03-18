namespace Hotelmanagement.Application.DTOs.Reservation
{
    public sealed class ReservationReadDto
    {
        public int Id { get; set; }
        public string Code { get; set; } = null!;
        public int GuestId { get; set; }
        public int RoomId { get; set; }
        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }
        public decimal TotalPrice { get; set; }
        public bool IsCancelled { get; set; }
    }
}
