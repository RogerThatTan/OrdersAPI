using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OrdersAPI.Data;
using OrdersAPI.Mappings;
using OrdersAPI.Models.Domain;
using OrdersAPI.Models.Request;
using OrdersAPI.Services;
using OrdersAPI.Services.Contracts;

namespace OrderAPI.Tests.UnitTests
{
    public class OrderServiceTests
    {
        private ServiceProvider CreateServiceProvider()
        {
            var services = new ServiceCollection();

            //DbContext 
            services.AddDbContext<AppDbContext>(options =>
                                options.UseInMemoryDatabase(Guid.NewGuid().ToString()));
            services.AddLogging();

            //Automapper
            services.AddAutoMapper(config =>
            {
                config.AddProfile<OrderMappingProfile>();
                config.AddProfile<ProductMappingProfile>();
            });

            //DI
            services.AddScoped<IOrderService, OrderService>();

            return services.BuildServiceProvider();

        }

        [Fact]
        public void CreateOrder_ShouldCalculateTotalAndPersistOrder()
        {
            var provider = CreateServiceProvider();

            var scope = provider.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            context.Products.Add(new Product
            {
                Id = 1,
                Name = "Test Product",
                Price = 500
            });

            context.SaveChanges();

            var service = scope.ServiceProvider.GetRequiredService<IOrderService>();
            var request = new CreateOrderRequest
            {
                Items = new List<OrderItemDTO>
                {
                    new OrderItemDTO { ProductId =1, Quantity = 2}
                }
            };

            var order = service.CreateOrder(request);
            Assert.Single(context.Orders);
            Assert.Equal(1000, order.TotalPrice);

        }


        [Fact]
        public void CreateOrder_ShouldThrow_WhenProductInvalid()
        {
            var provider = CreateServiceProvider();

            var scope = provider.CreateScope();

            var service = scope.ServiceProvider.GetRequiredService<IOrderService>();
            var request = new CreateOrderRequest
            {
                Items = new List<OrderItemDTO>
                {
                    new OrderItemDTO { ProductId = 99, Quantity = 1}
                }
            };

            Assert.Throws<ArgumentException>(() => service.CreateOrder(request));

        }

        [Fact]
        public void UpdateOrder_ShouldRecalculateTotal()
        {
            var provider = CreateServiceProvider();

            using var scope = provider.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            context.Products.Add(new Product
            {
                Id = 1,
                Name = "Test Product",
                Price = 500
            });

            context.SaveChanges();

            var service = scope.ServiceProvider.GetRequiredService<IOrderService>();
            var request = new CreateOrderRequest
            {
                Items = new List<OrderItemDTO>
                {
                    new OrderItemDTO { ProductId =1, Quantity = 2}
                }
            };

            var order = service.CreateOrder(new CreateOrderRequest
            {
                Items = new List<OrderItemDTO>
                {
                    new OrderItemDTO
                    {
                        ProductId = 1,
                        Quantity = 1
                    }
                }
            });


            var updated = service.UpdateOrder(order.Id, new UpdateOrderRequest
            {
                Items = new List<OrderItemDTO>
                {
                    new OrderItemDTO
                    {
                        ProductId =1,
                        Quantity = 3
                    }
                }
            });

            Assert.Equal(1500, order.TotalPrice);

        }


        [Fact]
        public void DeleteOrder_ShouldRemoveOrder()
        {
            var provider = CreateServiceProvider();

            using var scope = provider.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            context.Products.Add(new Product
            {
                Id = 1,
                Name = "Test Product",
                Price = 500
            });

            context.SaveChanges();

            var service = scope.ServiceProvider.GetRequiredService<IOrderService>();
            var request = new CreateOrderRequest
            {
                Items = new List<OrderItemDTO>
                {
                    new OrderItemDTO { ProductId =1, Quantity = 2}
                }
            };

            var order = service.CreateOrder(new CreateOrderRequest
            {
                Items = new List<OrderItemDTO>
                {
                    new OrderItemDTO
                    {
                        ProductId = 1,
                        Quantity = 1
                    }
                }
            });


            var result = service.DeleteOrder(order.Id);
            Assert.True(result);
            Assert.Empty(context.Orders);

        }

    }
}
