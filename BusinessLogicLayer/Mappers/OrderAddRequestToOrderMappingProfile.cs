using AutoMapper;
namespace BusinessLogicLayer.Mappers;
using BusinessLogicLayer.Dtos;
using DataAccessLayer.Entites;
public class OrderAddRequestToOrderMappingProfile : Profile
{
    public OrderAddRequestToOrderMappingProfile()
    {
        CreateMap<OrderAddRequest, Order>()
            .ForMember(dest => dest.UserId, op => op.MapFrom(src => src.UserId))
            .ForMember(dest => dest.OrderDate, op => op.MapFrom(src => src.OrderDate))
            .ForMember(dest => dest.OrderItems, op => op.MapFrom(src => src.OrderItems))
            .ForMember(dest => dest.TotalBill, op => op.Ignore())
            .ForMember(dest => dest._id, op => op.Ignore());
    }
}
