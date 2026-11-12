using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using OrdersAPI.Models;
using OrdersAPI.Services;
using OrdersAPI.Services.Contracts;

namespace OrdersAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            this._orderService = orderService;
        }


        [HttpGet]
        public IActionResult GetOrders()
        {
            return Ok(_orderService.GetOrders());
        }


        [HttpGet("{id}")]
        public IActionResult GetOrder([FromRoute] int id)
        {
            try
            {
                var order = _orderService.GetOrder(id);
                if(order == null)
                {
                    return NotFound();
                }

                return Ok(order);
            }
            catch(ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }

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
            try
            {
                var order = _orderService.CreateOrder(request);
                return CreatedAtAction(nameof(GetOrder), new { id = ((dynamic)order).Id }, order);

            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
