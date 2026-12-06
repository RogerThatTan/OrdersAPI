using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrdersAPI.Models.Request;
using OrdersAPI.Models.Response;
using OrdersAPI.Services.Contracts;

namespace OrdersAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly IMapper _mapper;

        public ProductsController(IProductService productService, IMapper mapper)
        {
            _productService = productService;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult GetProducts([FromQuery] int page = 1
            , [FromQuery] int pageSize = 10
            , [FromQuery] decimal? minPrice = null
            , [FromQuery] string? sortBy = null)
        {
            var products = _productService.GetProducts(page, pageSize, minPrice, sortBy);

            var response = _mapper.Map<List<ProductResponse>>(products);

            var finalResponse = new ApiResponse<List<ProductResponse>>
            {
                Data = response,
                Message = "Products retrieved successfully"
            };

            return Ok(finalResponse);

        }

        [HttpGet("{id}")]
        public IActionResult GetProduct(int id)
        {
            var product = _productService.GetProduct(id);

            var response = _mapper.Map<ProductResponse>(product);

            var finalResponse = new ApiResponse<ProductResponse>
            {
                Data = response,
                Message = "Product Retreived successfully"
            };

            return Ok(finalResponse);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> CreateProduct([FromBody] CreateProductRequest request)
        {
            var product = await _productService.CreateProduct(request);
            var response = _mapper.Map<ProductResponse>(product);

            var finalResponse = new ApiResponse<ProductResponse>
            {
                Data = response,
                Message = "Product Created Successfully"
            };

            return Ok(finalResponse);
        }

    }
}
