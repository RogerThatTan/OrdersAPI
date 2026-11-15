using OrdersAPI.Models.DTOs;
using System.ComponentModel.DataAnnotations;

namespace OrdersAPI.Models
{
    public class CreateOrderRequest
    {

        [Required]
        [MinLength(1)]
        public List<OrderItemDTO> Items { get; set; }

    }
}


