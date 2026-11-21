using OrdersAPI.Models.Domain;
using OrdersAPI.Models.Request;

namespace OrdersAPI.Services.Contracts
{
    public interface IOrderService
    {
        List<Order> GetOrders();
        Order? GetOrder(int id);
        Order CreateOrder(CreateOrderRequest request);
        Order? UpdateOrder(int id, UpdateOrderRequest request);
        bool DeleteOrder(int id);

    }
}
