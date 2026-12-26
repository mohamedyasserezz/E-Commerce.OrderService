using BusinessLogicLayer.ServiceContracts;
using BusinessLogicLayer.Services;
using BusinessLogicLayer.Mappers;   
using BusinessLogicLayer.Validators;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using BusinessLogicLayer.Polices;

namespace BusinessLogicLayer;

public static class DependencyInjection
{

    public static IServiceCollection AddBusinessLogicLayer(this IServiceCollection services)
    {

        //TODO: Add your business logic layer services here

         services.AddAutoMapper(_ => { }, typeof(OrderAddRequestToOrderMappingProfile).Assembly);
        services.AddValidatorsFromAssemblyContaining<OrderAddRequestValidator>();

        services.AddScoped<IOrderService, OrderServices>();
        services.AddTransient<IUserMicroservicesPolices, UsersMicroservicesPolicy>();
        return services;
    }
}
