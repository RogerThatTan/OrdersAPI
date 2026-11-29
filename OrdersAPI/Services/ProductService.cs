using Microsoft.Extensions.Caching.Memory;
using OrdersAPI.Data;
using OrdersAPI.Models.Domain;
using OrdersAPI.Models.Request;
using OrdersAPI.Services.Contracts;

namespace OrdersAPI.Services
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _context;
        //private readonly IMapper _mapper;
        private readonly IMemoryCache _cache;
        public ProductService(AppDbContext context, IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }



        public Product? GetProduct(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Invalid Product ID");
            }

            var product = _context.Products.FirstOrDefault(item => item.Id == id);

            return product;
        }

        public List<Product> GetProducts(int page, int pageSize, decimal? minPrice = null, string? sortBy = null)
        {
            var query = _context.Products.AsQueryable();

            //implementing filter

            if (minPrice.HasValue)
            {
                query = query.Where(item => item.Price > minPrice.Value);
            }

            //implementing sort

            if (sortBy != null)
            {
                var sortString = sortBy.ToLower();
                switch (sortString)
                {
                    case "price_asc":
                        query = query.OrderBy(item => item.Price);
                        break;
                    case "price_desc":
                        query = query.OrderByDescending(item => item.Price);
                        break;
                }
            }

            //implementing pagination

            query = query.Skip((page - 1) * pageSize)
                .Take(pageSize);

            var products = query.ToList();

            return products;
        }

        public async Task<Product> CreateProduct(CreateProductRequest request)
        {
            var product = new Product
            {
                Name = request.Name,
                Price = request.Price
            };

            _context.Products.Add(product);

            await _context.SaveChangesAsync();
            _cache.Remove("products");

            return product;
        }
    }
}
