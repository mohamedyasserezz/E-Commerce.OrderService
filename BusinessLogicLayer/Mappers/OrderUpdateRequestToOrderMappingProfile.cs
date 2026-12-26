using AutoMapper;  
using BusinessLogicLayer.Dtos;
using DataAccessLayer.Entites;

namespace BusinessLogicLayer.Mappers;

public class OrderUpdateRequestToOrderMappingProfile : Profile
{
    public OrderUpdateRequestToOrderMappingProfile()
    {
        CreateMap<OrderUpdateRequest, Order>()
            .ForMember(dest => dest.UserId, op => op.MapFrom(src => src.UserId))
            .ForMember(dest => dest.OrderId, op => op.MapFrom(src => src.OrderId))
            .ForMember(dest => dest.OrderDate, op => op.MapFrom(src => src.OrderDate))
            .ForMember(dest => dest.OrderItems, op => op.MapFrom(src => src.OrderItems))
            .ForMember(dest => dest.TotalBill, op => op.Ignore())
            .ForMember(dest => dest._id, op => op.Ignore());
    }
}
