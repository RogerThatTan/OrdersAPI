using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using OrdersAPI.Models;

namespace OrdersAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private static List<object> _orders = new List<object>();

        [HttpGet]
        public IActionResult GetOrders()
        {
   
            return Ok(_orders);
        }

        [HttpPost]
        public IActionResult CreateOrder([FromBody]CreateOrderRequest request)
        {   
            if(request == null || request.Items == null || request.Items.Any() == false)
            {
                return BadRequest("Invalid Order");
            }


            var order = new
            {
                Id = _orders.Count + 1,
                Items = request.Items
            };

            _orders.Add(order);

            return Ok(order);
        }
    }
}
