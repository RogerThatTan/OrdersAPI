namespace OrdersAPI.Models.Request
{
    public class UpdateOrderRequest
    {
        public List<OrderItemDTO> Items { get; set; }
    }
}
