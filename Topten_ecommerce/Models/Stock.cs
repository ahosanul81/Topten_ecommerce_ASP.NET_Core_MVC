using System.ComponentModel.DataAnnotations;

namespace Topten_ecommerce.Models
{
    public enum Unit
    {
        // Weight
        Kilogram = 1,
        Gram,
        Milligram,
        Pound,
        Ounce,
        Ton,

        // Volume
        Liter,
        Milliliter,
        Gallon,

        // Length
        Meter,
        Centimeter,
        Millimeter,
        Kilometer,
        Inch,
        Foot,

        // Area
        SquareMeter,
        SquareFoot,

        // Quantity
        Piece,
        Pair,
        Dozen,
        Set,
        Pack,
        Box,
        Bundle,
        Carton,
        Bottle,
        Can,
        Roll,
        Packet,
        Bag
    }
    public class Stock
    {
        public int StockId { get; set; }
        public double Quantity { get; set; }
        public required Unit Unit { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; }

        // nav 
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();

    }
}
