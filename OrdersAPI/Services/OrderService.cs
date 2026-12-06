using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using OrdersAPI.Adaptors;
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
        private readonly IMemoryCache _cache;
        private readonly PaymentService _paymentService;

        public OrderService(IMapper mapper, AppDbContext context, IMemoryCache cache, PaymentService paymentService)
        {
            _mapper = mapper;
            _context = context;
            _cache = cache;
            _paymentService = paymentService;
        }

        public Task<List<Order>> GetOrders()
        {

            var orders = _context.Orders.Include(o => o.Items).ToListAsync();
            return orders;
        }

        public Task<Order?> GetOrder(int id)
        {
            if (id < 0)
            {
                throw new ArgumentException("Invalid order id");
            }

            var order = _context.Orders.Include(o => o.Items).FirstOrDefaultAsync(item => item.Id == id);

            return order;

        }

        public async Task<Order> CreateOrder(CreateOrderRequest request, string idempotencyKey)
        {
            if (_cache.TryGetValue(idempotencyKey, out Order existingOrder))
            {
                return existingOrder;

            }

            if (request.Items.Count > 10)
            {
                throw new ArgumentException("Cannot order more than 10 items");
            }

            Console.WriteLine("Creating order with {0} items", request.Items.Count());

            decimal totalPrice = 0;

            //Mapping DTOs

            var orderItems = new List<OrderItem>();

            //Fixing N+1 Queries
            var productIds = request.Items
                .Select(i => i.ProductId)
                .ToList();


            if (_cache.TryGetValue("products", out List<Product> products) == false)
            {
                products = await _context.Products
                   .Where(p => productIds
                   .Contains(p.Id))
                   .ToListAsync();

                _cache.Set("products", products, TimeSpan.FromMinutes(5));
            }


            var productMap = products.ToDictionary(p => p.Id);


            foreach (var item in request.Items)
            {
                if (item.Quantity <= 0)
                {
                    throw new ArgumentException("Quantity must be greater than 0");
                }

                if (!productMap.TryGetValue(item.ProductId, out var product))
                {
                    throw new ArgumentException($"Invalid Product Id {item.ProductId}");
                }

                totalPrice += product.Price * item.Quantity;

                orderItems.Add(_mapper.Map<OrderItem>(item));
            }

            //This is N+1 issue
            //foreach (var item in request.Items)
            //{
            //    if (item.Quantity <= 0)
            //    {
            //        throw new ArgumentException("Quantity must be greater than 0");
            //    }


            //    var product = await _context.Products.FirstOrDefaultAsync(i => i.Id == item.ProductId);
            //    if (product == null)
            //    {
            //        throw new ArgumentException($"Invalid Product Id {item.ProductId}");
            //    }


            //    totalPrice += product.Price * item.Quantity;

            //    orderItems.Add(_mapper.Map<OrderItem>(item));
            //}

            var order = new Order
            {
                Items = orderItems,
                TotalPrice = totalPrice
            };

            int retries = 3;
            var paymentResult = false;

            while (retries > 0)
            {
                var paymentTask = _paymentService.ProcessPayment(totalPrice);

                if (await Task.WhenAny(paymentTask, Task.Delay(5000)) == paymentTask)
                {
                    paymentResult = paymentTask.Result;
                }

                if (paymentResult)
                {
                    break;
                }

                retries--;
            }

            if (!paymentResult)
            {
                throw new Exception("Payment Failed");
            }

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            _cache.Set(idempotencyKey, order, TimeSpan.FromMinutes(5));

            return order;

        }

        public async Task<Order?> UpdateOrder(int id, UpdateOrderRequest request)
        {
            //fetch exisiting order

            var order = await _context.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == id);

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
            var productIds = request.Items.Select(i => i.ProductId).ToList();

            if (_cache.TryGetValue("products", out List<Product> products) == false)
            {
                products = await _context.Products
                   .Where(p => productIds
                   .Contains(p.Id))
                   .ToListAsync();

                _cache.Set("products", products, TimeSpan.FromMinutes(5));
            }
            var productMap = products.ToDictionary(p => p.Id);

            foreach (var item in request.Items)
            {
                if (item.Quantity <= 0)
                {
                    throw new ArgumentException("Quantity must be greater than 0");
                }

                if (!productMap.TryGetValue(item.ProductId, out var product))
                {
                    throw new ArgumentException($"Invalid Product Id {item.ProductId}");
                }

                totalPrice += product.Price * item.Quantity;

                updatedItems.Add(_mapper.Map<OrderItem>(item));
            }

            order.Items = updatedItems;
            order.TotalPrice = totalPrice;
            await _context.SaveChangesAsync();

            return order;

        }

        public async Task<bool> DeleteOrder(int id)
        {
            var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                return false;
            }

            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
