namespace Hotelmanagement.Domain.Entities
{
    public sealed class Table
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public int Seats { get; set; }
    }
}
