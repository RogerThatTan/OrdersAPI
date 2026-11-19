using OrdersAPI.Models.Domain;

namespace OrdersAPI.Services.Contracts
{
    public interface IUserService
    {
        User CreateUser(string username, string password);
        User? Authenticate(string username, string password);
    }
}
