using System.ComponentModel.DataAnnotations;

namespace product_api.Models
{
    public class Product
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public int Price { get; set; }
        [Required]
        public int Stock { get; set; }
        
    }
}
