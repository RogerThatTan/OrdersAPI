using OrdersAPI.Data;
using OrdersAPI.Models.Domain;
using OrdersAPI.Services.Contracts;

namespace OrdersAPI.Services
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _context;
        //private readonly IMapper _mapper;

        public ProductService(AppDbContext context)
        {
            _context = context;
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

        public List<Product> GetProducts(int page, int pageSize)
        {

            //implementing pagination
            var products = _context.Products
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return products;
        }
    }
}
