using Microsoft.EntityFrameworkCore;

namespace Topten_ecommerce.Models
{
    public class ProductDbContext:DbContext
    {
        public ProductDbContext(DbContextOptions<ProductDbContext> options):base(options) 
        {
            
        }

        DbSet<Product> Products { get; set; }
        DbSet<Category> Categories { get; set; }
        DbSet<Stock> Stocks { get; set; }
        DbSet<Discount> Discounts { get; set; }
    }
}
