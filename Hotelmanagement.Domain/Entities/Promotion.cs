namespace Hotelmanagement.Domain.Entities
{
    public sealed class Promotion : BaseEntity
    {
        public string Code { get; set; } = null!;
        public string? Description { get; set; }
        public decimal DiscountPercentage { get; set; }
    }
}
