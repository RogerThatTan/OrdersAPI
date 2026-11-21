using AutoMapper;
using Microsoft.EntityFrameworkCore;
using OrdersAPI.Data;
using OrdersAPI.Models.Domain;
using OrdersAPI.Models.Request;
using OrdersAPI.Services.Contracts;

namespace OrdersAPI.Services
{
    public class OrderService : IOrderService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public OrderService(IMapper mapper, AppDbContext context)
        {
            _mapper = mapper;
            _context = context;
        }

        public List<Order> GetOrders()
        {

            var orders = _context.Orders.Include(o => o.Items).ToList();
            return orders;
        }

        public Order? GetOrder(int id)
        {
            if (id < 0)
            {
                throw new ArgumentException("Invalid order id");
            }

            var order = _context.Orders.Include(o => o.Items).FirstOrDefault(item => item.Id == id);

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


                var product = _context.Products.FirstOrDefault(i => i.Id == item.ProductId);
                if (product == null)
                {
                    throw new ArgumentException($"Invalid Product Id {item.ProductId}");
                }


                totalPrice += product.Price * item.Quantity;

                orderItems.Add(_mapper.Map<OrderItem>(item));
            }

            var order = new Order
            {
                Items = orderItems,
                TotalPrice = totalPrice
            };

            _context.Orders.Add(order);
            _context.SaveChanges();

            return order;

        }

        public Order? UpdateOrder(int id, UpdateOrderRequest request)
        {
            //fetch exisiting order

            var order = _context.Orders
                .Include(o => o.Items)
                .FirstOrDefault(o => o.Id == id);

            if (order == null)
            {
                return null;
            }

            if (request.Items == null || !request.Items.Any())
            {
                throw new ArgumentException("Invalid order iems");
            }

            decimal totalPrice = 0;

            //Mapping DTOs

            var updatedItems = new List<OrderItem>();

            foreach (var item in request.Items)
            {
                if (item.Quantity <= 0)
                {
                    throw new ArgumentException("Quantity must be greater than 0");
                }


                var product = _context.Products.FirstOrDefault(i => i.Id == item.ProductId);
                if (product == null)
                {
                    throw new ArgumentException($"Invalid Product Id {item.ProductId}");
                }


                totalPrice += product.Price * item.Quantity;

                updatedItems.Add(_mapper.Map<OrderItem>(item));
            }

            order.Items = updatedItems;
            order.TotalPrice = totalPrice;
            _context.SaveChanges();

            return order;

        }

        public bool DeleteOrder(int id)
        {
            var order = _context.Orders.FirstOrDefault(o => o.Id == id);

            if (order == null)
            {
                return false;
            }

            _context.Orders.Remove(order);
            _context.SaveChanges();

            return true;
        }
    }
}
