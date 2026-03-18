using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Hotelmanagement.Domain.Entities.Restaurants
{
    public class MenuItem : BaseEntity
    {
        public int CategoryId { get; set; }

        [StringLength(200)]
        [Unicode(false)]
        public string Name { get; set; } = null!;

        [StringLength(500)]
        public string? Description { get; set; }

        [Column(TypeName = "decimal(10, 2)")]
        public decimal Price { get; set; }
        [Column(TypeName = "decimal(10, 2)")]
        public decimal? AdditionalPrice { get; set; }

        [StringLength(255)]
        [Unicode(false)]
        public string? ImageUrl { get; set; }

        public bool? IsAvailable { get; set; } = true;

        [NotMapped]
        public IFormFile? ImageFile { get; set; }

        //[ValidateNever]
        [ForeignKey("CategoryId")]
        [InverseProperty("MenuItems")]
        public virtual MenuCategory Category { get; set; } = null!;
    }
}
