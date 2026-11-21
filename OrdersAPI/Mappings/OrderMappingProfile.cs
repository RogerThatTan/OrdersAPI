using AutoMapper;
using OrdersAPI.Models.Domain;
using OrdersAPI.Models.Request;
using OrdersAPI.Models.Response;

namespace OrdersAPI.Mappings
{
    public class OrderMappingProfile : Profile
    {
        public OrderMappingProfile()
        {
            CreateMap<OrderItemDTO, OrderItem>().ReverseMap();
            CreateMap<Order, OrderResponseV1>();

            CreateMap<Order, OrderResponseV2>()
                .ForMember(dest => dest.Amount, opt => opt.MapFrom(src => src.TotalPrice));
        }
    }
}
