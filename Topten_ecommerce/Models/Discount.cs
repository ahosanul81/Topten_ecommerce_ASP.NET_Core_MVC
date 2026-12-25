using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Topten_ecommerce.Models
{
    public class Discount
    {
        public int DiscountId { get; set; }

        [Column(TypeName = "decimal(3,2)")]
        public decimal DiscountPercent { get; set; }

        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; }

        //nav
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
