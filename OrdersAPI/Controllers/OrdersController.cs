using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrdersAPI.Models.Request;
using OrdersAPI.Models.Response;
using OrdersAPI.Services.Contracts;

namespace OrdersAPI.Controllers
{
    [Route("api/v1/orders")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly IMapper _mapper;

        public OrdersController(IOrderService orderService, IMapper mapper)
        {
            this._orderService = orderService;
            _mapper = mapper;
        }


        [HttpGet]
        public IActionResult GetOrders()
        {

            var orders = _orderService.GetOrders();


            var response = _mapper.Map<List<OrderResponseV1>>(orders);


            var finalResponse = new ApiResponse<IEnumerable<OrderResponseV1>>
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
                if (id == -1)
                {
                    throw new Exception("Simulated Failure");

                }

                var order = _orderService.GetOrder(id);

                if (order == null)
                {
                    return NotFound();
                }

                var response = _mapper.Map<OrderResponseV1>(order);

                var finalResponse = new ApiResponse<OrderResponseV1>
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

                var response = _mapper.Map<OrderResponseV1>(order);

                var finalResponse = new ApiResponse<OrderResponseV1>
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

        [HttpPut("{id}")]
        public IActionResult UpdateOrder(int id, UpdateOrderRequest request)
        {
            try
            {
                var updateOrder = _orderService.UpdateOrder(id, request);
                if (updateOrder == null)
                {
                    return NotFound();
                }

                var response = _mapper.Map<OrderResponseV1>(updateOrder);
                var finalResponse = new ApiResponse<OrderResponseV1>
                {
                    Data = response,
                    Message = "Order Updated Successfull"
                };

                return Ok(finalResponse);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteOrder(int id)
        {
            var isDeleted = _orderService.DeleteOrder(id);

            if (!isDeleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
