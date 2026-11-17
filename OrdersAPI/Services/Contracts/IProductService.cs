using OrdersAPI.Models.Domain;

namespace OrdersAPI.Services.Contracts
{
    public interface IProductService
    {
        List<Product> GetProducts(int page, int pageSize);
        Product? GetProduct(int id);
    }
}
