namespace Hotelmanagement.Domain.Entities
{
    public class BaseEntity
    {
        public int Id { get; set; }
        public bool? IsDeleted { get; set; } = false;
        public int? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int? LastUpdatedBy { get; set; }
        public DateTime? LastUpdatedDate { get; set; }
    }
}
