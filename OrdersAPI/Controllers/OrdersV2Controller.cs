using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrdersAPI.Models.Request;
using OrdersAPI.Models.Response;
using OrdersAPI.Services.Contracts;

namespace OrdersAPI.Controllers
{
    [Route("api/v2/orders")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class OrdersV2Controller : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly IMapper _mapper;

        public OrdersV2Controller(IOrderService orderService, IMapper mapper)
        {
            this._orderService = orderService;
            _mapper = mapper;
        }


        [HttpGet]
        public async Task<IActionResult> GetOrders()
        {

            var orders = await _orderService.GetOrders();


            var response = _mapper.Map<List<OrderResponseV2>>(orders);


            var finalResponse = new ApiResponse<IEnumerable<OrderResponseV2>>
            {
                Data = response,
                Message = "Orders Retrieved Successfully"
            };

            return Ok(finalResponse);
        }


        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<OrderResponseV2>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetOrder([FromRoute] int id)
        {
            try
            {
                var order = await _orderService.GetOrder(id);

                if (order == null)
                {
                    return NotFound();
                }

                var response = _mapper.Map<OrderResponseV2>(order);

                var finalResponse = new ApiResponse<OrderResponseV2>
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

                var response = _mapper.Map<OrderResponseV2>(order);

                var finalResponse = new ApiResponse<OrderResponseV2>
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

                var response = _mapper.Map<OrderResponseV2>(updateOrder);
                var finalResponse = new ApiResponse<OrderResponseV2>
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
