using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Topten_ecommerce.Models
{
    public class Category
    {
        public int CategoryId { get; set; }
        public required string CategoryName { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; }

        //nav
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
