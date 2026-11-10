using OrdersAPI.Models;

namespace OrdersAPI.Services.Contracts
{
    public interface IOrderService
    {
        List<object> GetOrders();
        object? GetOrder(int id);
        object CreateOrder(CreateOrderRequest request);

    }
}
