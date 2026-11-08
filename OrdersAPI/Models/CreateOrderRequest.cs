using System.ComponentModel.DataAnnotations;

namespace OrdersAPI.Models
{
    public class CreateOrderRequest
    {

        [Required]
        [MinLength(1)]
        public List<OrderItem> Items { get; set; }

    }
}


