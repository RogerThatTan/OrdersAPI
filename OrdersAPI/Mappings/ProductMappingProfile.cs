using AutoMapper;
using OrdersAPI.Models.Domain;
using OrdersAPI.Models.Response;

namespace OrdersAPI.Mappings
{
    public class ProductMappingProfile : Profile
    {
        public ProductMappingProfile()
        {
            CreateMap<Product, ProductResponse>();

        }
    }
}
