using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hotelmanagement.Domain.Entities
{
    public class Offer : BaseEntity
    {
        [Required]
        [StringLength(150)]
        public string Title { get; set; } = null!;
        [Required]
        [StringLength(250)]
        public string Message { get; set; } = null!;
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
        [NotMapped]
        public bool IsExpired { get; set; }

    }
}
