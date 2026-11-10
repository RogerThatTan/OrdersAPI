using OrdersAPI.Models;
using OrdersAPI.Services.Contracts;
using System.Runtime.InteropServices;

namespace OrdersAPI.Services
{
    public class OrderService : IOrderService
    {
        private static List<object> _orders = new List<object>();

        public List<object> GetOrders()
        {
            return _orders;
        }

        public object? GetOrder(int id)
        {
            if (id < 0)
            {
                throw new ArgumentException("Invalid order id");
            }

            var order = _orders.FirstOrDefault(item => ((dynamic)item).Id == id);

            return order;

        }

        public object CreateOrder(CreateOrderRequest request)
        {
            if (request.Items.Count > 10)
            {
                throw new ArgumentException("Cannot order more than 10 items");
            }

            Console.WriteLine("Creating order with {0} items", request.Items.Count());

            decimal totalPrice = 0;

            foreach (var item in request.Items)
            {
                totalPrice += item.Price * item.Quantity;
            }

            var order = new
            {
                Id = _orders.Count + 1,
                Items = request.Items,
                TotalPrice = totalPrice
            };

            _orders.Add(order);

            return order;

        }

    }
}
