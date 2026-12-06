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
        public async Task<IActionResult> GetOrders()
        {

            var orders = await _orderService.GetOrders();


            var response = _mapper.Map<List<OrderResponseV1>>(orders);


            var finalResponse = new ApiResponse<IEnumerable<OrderResponseV1>>
            {
                Data = response,
                Message = "Orders Retrieved Successfully"
            };

            return Ok(finalResponse);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrder([FromRoute] int id)
        {
            try
            {
                if (id == -1)
                {
                    throw new Exception("Simulated Failure");

                }

                var order = await _orderService.GetOrder(id);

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
        public async Task<IActionResult> Search([FromQuery] string status)
        {
            //To be implement later

            return Ok(status);
        }


        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request, [FromHeader] string idempotencyKey)
        {
            try
            {
                var order = await _orderService.CreateOrder(request, idempotencyKey);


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
        public async Task<IActionResult> UpdateOrder(int id, UpdateOrderRequest request)
        {
            try
            {
                var updateOrder = await _orderService.UpdateOrder(id, request);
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
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var isDeleted = await _orderService.DeleteOrder(id);

            if (!isDeleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
