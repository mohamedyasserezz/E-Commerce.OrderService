using AutoMapper;
using BusinessLogicLayer.Dtos;
using DataAccessLayer.Entites;

namespace BusinessLogicLayer.Mappers;

public class OrderItemUpdateRequestToOrderMappingProfile : Profile
{
    public OrderItemUpdateRequestToOrderMappingProfile()
    {
        CreateMap<OrderItemUpdateRequest, OrderItem>()
            .ForMember(dest => dest.ProductId, op => op.MapFrom(src => src.ProductId))
            .ForMember(dest => dest.Quantity, op => op.MapFrom(src => src.Quantity))
            .ForMember(dest => dest.UnitPrice, op => op.MapFrom(src => src.UnitPrice))
            .ForMember(dest => dest.TotalPrice, op => op.Ignore())
            .ForMember(dest => dest._id, op => op.Ignore());
    }
}
