using AutoMapper;
using BusinessLogicLayer.Dtos;
using DataAccessLayer.Entites;

namespace BusinessLogicLayer.Mappers;

public class OrderToOrderResponseMappingProfile : Profile
{
    public OrderToOrderResponseMappingProfile()
    {
        CreateMap<Order, OrderResponse>()
            .ForMember(dest => dest.OrderId, op => op.MapFrom(src => src.OrderId))
            .ForMember(dest => dest.UserId, op => op.MapFrom(src => src.UserId))
            .ForMember(dest => dest.OrderDate, op => op.MapFrom(src => src.OrderDate))
            .ForMember(dest => dest.OrderItems, op => op.MapFrom(src => src.OrderItems))
            .ForMember(dest => dest.TotalBill, op => op.MapFrom(src => src.TotalBill));
    }
}
