using OrdersAPI.Models.Domain;

namespace OrdersAPI.Services.Contracts
{
    public interface IProductService
    {
        List<Product> GetProducts();
        Product? GetProduct(int id);
    }
}
