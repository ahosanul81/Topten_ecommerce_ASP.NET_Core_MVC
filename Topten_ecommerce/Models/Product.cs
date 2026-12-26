using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Topten_ecommerce.Models
{
    public class Product
    {
        public int ProductId { get; set; }

        [StringLength(100), Display(Name = "Product Name")]
        public required string ProductName { get; set; }

        public int CategoryId { get; set; }
        [ForeignKey("CategoryId")]
        public virtual Category Category { get; set; } = null!;

        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }

        public int? DiscountId { get; set; }
        public virtual Discount? Discount { get; set; } = null!;

        public int? StockId { get; set; }
        public virtual Stock? Stock { get; set; } = null!;

        public string ImageUrl { get; set; } = string.Empty;

        public string? Description { get; set; }

        public bool IsDeleted { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; } 


    }
}
