using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Topten_ecommerce.Models.ViewModel
{
    public class ProductVM
    {

        [StringLength(100), Display(Name = "Product Name")]
        public required string ProductName { get; set; }

        public int CategoryId { get; set; }

        public decimal Price { get; set; }

        public int? DiscountPercent { get; set; }

        public int? Stock { get; set; }
        public string? Description { get; set; }
        public IFormFile? ImageFile { get; set; } 

    }
}
