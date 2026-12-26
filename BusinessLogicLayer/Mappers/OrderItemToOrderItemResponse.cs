using AutoMapper;
using BusinessLogicLayer.Dtos;
using DataAccessLayer.Entites;

namespace BusinessLogicLayer.Mappers
{
    public class OrderItemToOrderItemResponseMappingProfile : Profile
    {
        public OrderItemToOrderItemResponseMappingProfile()
        {
            CreateMap<OrderItem, OrderItemResponse>()
                .ForMember(dest => dest.ProductId, op => op.MapFrom(src => src.ProductId))
                .ForMember(dest => dest.UnitPrice, op => op.MapFrom(src => src.UnitPrice))
                .ForMember(dest => dest.Quantity, op => op.MapFrom(src => src.Quantity))
                .ForMember(dest => dest.TotalPrice, op => op.MapFrom(src => src.TotalPrice));
        }
    }
}
