using System.ComponentModel.DataAnnotations;

namespace order_api.Model
{
    public class Order
    {
        public int Id { get; set; }
        [Required]
        public int ProductId { get; set; }
        [Required]
        public int Quantity { get; set; }
        [Required]
        public int TotalPrice { get; set; }
    }
}
