using OrdersAPI.Models.Domain;

namespace OrdersAPI.Services.Contracts
{
    public interface IProductService
    {
        List<Product> GetProducts(int page, int pageSize, decimal? minPrice = null, string? sortBy = null);
        Product? GetProduct(int id);
    }
}
