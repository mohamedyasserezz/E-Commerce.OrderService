using AutoMapper;
using BusinessLogicLayer.Dtos;

namespace BusinessLogicLayer.Mappers;

public class ProductDtoToOrderItemResponseMappingProfile : Profile
{
    public ProductDtoToOrderItemResponseMappingProfile()
    {
        CreateMap<ProductDto, OrderItemResponse>()
            .ForMember(dest => dest.ProductName, op => op.MapFrom(src => src.ProductName))
            .ForMember(dest => dest.Category, op => op.MapFrom(src => src.Category));
    }
}
