using OrdersAPI.Models;

namespace OrdersAPI.Services.Contracts
{
    public interface IOrderService
    {
        List<Order> GetOrders();
        Order? GetOrder(int id);
        Order CreateOrder(CreateOrderRequest request);

    }
}
