using AutoMapper;
using OrdersAPI.Models.Domain;
using OrdersAPI.Models.Request;
using OrdersAPI.Services.Contracts;

namespace OrdersAPI.Services
{
    public class OrderService : IOrderService
    {
        private static List<Order> _orders = new List<Order>();

        private static List<Product> _products = new List<Product>
        {
            new Product {Id = 1, Name = " Laptop", Price = 5000},
            new Product {Id = 2, Name = " Mouse", Price = 100},
            new Product {Id = 3, Name = " Keyboard", Price = 200},

        };

        private readonly IMapper _mapper;

        public OrderService(IMapper mapper)
        {
            _mapper = mapper;
        }

        public List<Order> GetOrders()
        {
            return _orders;
        }

        public Order? GetOrder(int id)
        {
            if (id < 0)
            {
                throw new ArgumentException("Invalid order id");
            }

            var order = _orders.FirstOrDefault(item => item.Id == id);

            return order;

        }

        public Order CreateOrder(CreateOrderRequest request)
        {
            if (request.Items.Count > 10)
            {
                throw new ArgumentException("Cannot order more than 10 items");
            }

            Console.WriteLine("Creating order with {0} items", request.Items.Count());

            decimal totalPrice = 0;

            //Mapping DTOs

            var orderItems = new List<OrderItem>();

            foreach (var item in request.Items)
            {
                if (item.Quantity <= 0)
                {
                    throw new ArgumentException("Quantity must be greater than 0");
                }


                var product = _products.FirstOrDefault(i => i.Id == item.ProductId);
                if (product == null)
                {
                    throw new ArgumentException($"Invalid Product Id {item.ProductId}");
                }


                totalPrice += product.Price * item.Quantity;

                orderItems.Add(_mapper.Map<OrderItem>(item));
            }

            var order = new Order
            {
                Id = _orders.Count + 1,
                Items = orderItems,
                TotalPrice = totalPrice
            };

            _orders.Add(order);

            return order;

        }

    }
}
