using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Hotelmanagement.Domain.Entities.Restaurants
{
    public class MenuCategory : BaseEntity
    {
        [StringLength(150)]
        [Unicode(false)]
        public string Name { get; set; } = null!;

        [StringLength(500)]
        public string? Description { get; set; }

        [StringLength(255)]
        [Unicode(false)]
        public string? ImageUrl { get; set; }
        [NotMapped]
        public IFormFile? ImageFile { get; set; }
        public bool IsActive { get; set; } = true;

        // 🔁 Self reference (Parent)
        public int? ParentCategoryId { get; set; }
        public int DisplayOrder { get; set; }


        [ForeignKey(nameof(ParentCategoryId))]
        public MenuCategory? ParentCategory { get; set; }

        // 🔁 Children
        public ICollection<MenuCategory> ChildCategories { get; set; } = new List<MenuCategory>();

        //[ValidateNever]
        [InverseProperty("Category")]
        public virtual ICollection<MenuItem> MenuItems { get; set; } = new List<MenuItem>();
    }
}
