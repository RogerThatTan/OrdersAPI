using OrdersAPI.Models.Domain;
using OrdersAPI.Models.Request;

namespace OrdersAPI.Services.Contracts
{
    public interface IOrderService
    {
        List<Order> GetOrders();
        Order? GetOrder(int id);
        Order CreateOrder(CreateOrderRequest request);

    }
}
