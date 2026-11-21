using OrdersAPI.Models.Request;

namespace OrdersAPI.Models.Response
{
    public class OrderResponseV2
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; }
        public List<OrderItemDTO> Items { get; set; }

    }
}
