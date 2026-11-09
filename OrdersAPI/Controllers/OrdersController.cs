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

        [HttpGet("{id}")]
        public IActionResult GetOrder([FromRoute] int id)
        {
            if (id < 0)
            {
                return BadRequest("Invalid Order ID");
            }


            var order = _orders.FirstOrDefault(item => ((dynamic)item).Id == id);

            if(order == null)
            {
                return NotFound();
            }

            return Ok(order);

        }

        [HttpGet("search")]
        public IActionResult Search([FromQuery] string status)
        {
            //To be implement later

            return Ok(status);
        } 


        [HttpPost]
        public IActionResult CreateOrder([FromBody]CreateOrderRequest request)
        {   
           
            var order = new
            {
                Id = _orders.Count + 1,
                Items = request.Items
            };

            _orders.Add(order);

            return CreatedAtAction(nameof(GetOrder), new { id = order.Id },order);
        }
    }
}
