using Microsoft.AspNetCore.Mvc;
using OrdersAPI.Models;
using OrdersAPI.Models.DTOs;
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

            var orders = _orderService.GetOrders();
            var response = orders.Select(order => new OrderResponse
            {
                TotalPrice = order.TotalPrice,
                Id = order.Id,
            });

            var finalResponse = new ApiResponse<IEnumerable<OrderResponse>>
            {
                Data = response,
                Message = "Orders Retrieved Successfully"
            };

            return Ok(finalResponse);
        }


        [HttpGet("{id}")]
        public IActionResult GetOrder([FromRoute] int id)
        {
            try
            {
                var order = _orderService.GetOrder(id);

                if (order == null)
                {
                    return NotFound();
                }

                var response = new OrderResponse
                {
                    Id = order.Id,
                    TotalPrice = order.TotalPrice,
                };

                var finalResponse = new ApiResponse<OrderResponse>
                {
                    Data = response,
                    Message = "Order Retrieved Successfully"
                };

                return Ok(finalResponse);
            }
            catch (ArgumentException ex)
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
        public IActionResult CreateOrder([FromBody] CreateOrderRequest request)
        {
            try
            {
                var order = _orderService.CreateOrder(request);


                //using order response from DTO

                var response = new OrderResponse
                {
                    Id = order.Id,
                    TotalPrice = order.TotalPrice,
                };

                var finalResponse = new ApiResponse<OrderResponse>
                {
                    Data = response,
                    Message = "Order Created Successfully"
                };

                return Ok(finalResponse);
            }

            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
