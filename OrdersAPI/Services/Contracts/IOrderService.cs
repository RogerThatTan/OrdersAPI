using OrdersAPI.Models.Domain;
using OrdersAPI.Models.Request;

namespace OrdersAPI.Services.Contracts
{
    public interface IOrderService
    {
        Task<List<Order>> GetOrders();
        Task<Order?> GetOrder(int id);
        Task<Order> CreateOrder(CreateOrderRequest request, string idempotencyKey);
        Task<Order?> UpdateOrder(int id, UpdateOrderRequest request);
        Task<bool> DeleteOrder(int id);

    }
}
