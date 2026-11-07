using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrdersAPI.Models;

namespace OrdersAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetOrders()
        {
            var orders = new List<object>
            {   

                new { OrderId = 1, CustomerName = "John Doe", TotalAmount = 100.50 },
                new { OrderId = 2, CustomerName = "Jane Smith", TotalAmount = 75.25 },
                new { OrderId = 3, CustomerName = "Bob Johnson", TotalAmount = 200.00 }
                
            };

            return Ok(orders);
        }

        [HttpPost]
        public IActionResult CreateOrder([FromBody]CreateOrderRequest request)
        {


            return Ok(request);
        }
    }
}
