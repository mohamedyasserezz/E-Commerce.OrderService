using BusinessLogicLayer.ServiceContracts;
using BusinessLogicLayer.Dtos;
using MongoDB.Driver;
using DataAccessLayer.Entites;
using DataAccessLayer.RepositoryContracts;
using AutoMapper;
using FluentValidation;
using BusinessLogicLayer.HttpClients;

namespace BusinessLogicLayer.Services;

internal class OrderServices(
    IOrderRepository orderRepository,
    IMapper mapper,
    IValidator<OrderAddRequest> orderAddValidator,
    IValidator<OrderUpdateRequest> orderUpdateValidator,
    IValidator<OrderItemAddRequest> orderItemAddValidator,
    IValidator<OrderItemUpdateRequest> orderItemUpdateValidator,
    UserMicroserviceClient _userMicroserviceClient,
    ProductHttpClient _productHttpClient
    ) : IOrderService
{
    public async Task<OrderResponse?> AddOrder(OrderAddRequest orderRequest)
    {
        if (orderRequest is null)
            throw new ArgumentNullException(nameof(orderRequest));


        var validationResult = await orderAddValidator.ValidateAsync(orderRequest);

        if (!validationResult.IsValid)
        {
            var errors = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));

            throw new ValidationException(errors);
        }

        foreach (var item in orderRequest.OrderItems)
        {
            var itemValidationResult = await orderItemAddValidator.ValidateAsync(item);

            if (!itemValidationResult.IsValid)
            {
                var errors = string.Join(", ", itemValidationResult.Errors.Select(e => e.ErrorMessage));
                throw new ValidationException(errors);
            }

            var product = await _productHttpClient.GetProductByIdAsync(item.ProductId);

            if (product is null)
            {
                throw new ValidationException($"Product with ID {item.ProductId} does not exist.");
            }


        }


        var user = await _userMicroserviceClient.GetUserByIdAsync(orderRequest.UserId);
        if (user is null)
        {
            throw new ValidationException($"User with ID {orderRequest.UserId} does not exist.");
        }

        var order = mapper.Map<Order>(orderRequest);


        foreach( var item in order.OrderItems)
        {
            item.TotalPrice = item.UnitPrice * item.Quantity;
        }

        order.TotalBill = order.OrderItems.Sum(i => i.TotalPrice);


        var createdOrder = await orderRepository.AddOrder(order);

        if (createdOrder is null)
            return null;

        return mapper.Map<OrderResponse>(createdOrder);
    }

    public async Task<OrderResponse?> UpdateOrder(OrderUpdateRequest orderRequest)
    {
        if (orderRequest is null)
            throw new ArgumentNullException(nameof(orderRequest));

        var validationResult = await orderUpdateValidator.ValidateAsync(orderRequest);

        if (!validationResult.IsValid)
        {
            var errors = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
            throw new ValidationException(errors);
        }

        foreach (var item in orderRequest.OrderItems)
        {
            var itemValidationResult = await orderItemUpdateValidator.ValidateAsync(item);
            if (!itemValidationResult.IsValid)
            {
                var errors = string.Join(", ", itemValidationResult.Errors.Select(e => e.ErrorMessage));
                throw new ValidationException(errors);
            }

            var product = await _productHttpClient.GetProductByIdAsync(item.ProductId);

            if (product is null)
            {
                throw new ValidationException($"Product with ID {item.ProductId} does not exist.");
            }
        }

        //TODO: Check if the order exists before updating
        


        var user = await _userMicroserviceClient.GetUserByIdAsync(orderRequest.UserId);
        if (user is null)
        {
            throw new ValidationException($"User with ID {orderRequest.UserId} does not exist.");
        }

        var order = mapper.Map<Order>(orderRequest);

        foreach (var item in order.OrderItems)
        {
            item.TotalPrice = item.UnitPrice * item.Quantity;
        }

        order.TotalBill = order.OrderItems.Sum(i => i.TotalPrice);

        var updatedOrder = orderRepository.UpdateOrder(order);

        if (updatedOrder is null)
            return null;


        return mapper.Map<OrderResponse>(updatedOrder);
    }
    public async Task<bool> DeleteOrder(Guid orderId)
    {
        var filter = Builders<Order>.Filter.Eq(Order => Order.OrderId, orderId);

        var order = await orderRepository.GetOrderByConditionAsync(filter);

        if (order is null) return false;

        return await orderRepository.DeleteOrder(orderId);
    }

    public async Task<OrderResponse?> GetOrderByConditionAsync(FilterDefinition<Order> filter)
    {
        var order = await orderRepository.GetOrderByConditionAsync(filter);


        var orderResponse = mapper.Map<OrderResponse>(order);




        if (order is null) return null;

        if (orderResponse is null) return null;

        foreach (var item in orderResponse.OrderItems)
        {
            var product = await _productHttpClient.GetProductByIdAsync(item.ProductId);
            if (product is not null)
            {
                mapper.Map(product, item);
            }
        }

        return orderResponse;
    }

    public async Task<List<OrderResponse>> GetOrdersAsync()
    {
        var orders = await orderRepository.GetOrdersAsync();

        var orderResponses = mapper.Map<List<OrderResponse>>(orders);

        foreach (var orderResponse in orderResponses)
        {
            if (orderResponse.OrderItems is not null)
            {
                foreach (var item in orderResponse.OrderItems)
                {
                    var product = await _productHttpClient.GetProductByIdAsync(item.ProductId);
                    if (product is not null)
                    {
                        mapper.Map(product, item);
                    }
                }
            }
        }

        return orderResponses;
    }

    public async Task<List<OrderResponse>> GetOrdersByConditionAsync(FilterDefinition<Order> filter)
    {
        var orders = await orderRepository.GetOrdersByConditionAsync(filter);

        if(orders is null || !orders.Any()) return new List<OrderResponse>();

        var orderResponses = mapper.Map<List<OrderResponse>>(orders);

        foreach (var orderResponse in orderResponses)
        {
            if (orderResponse.OrderItems is not null)
            {
                foreach (var item in orderResponse.OrderItems)
                {
                    var product = await _productHttpClient.GetProductByIdAsync(item.ProductId);
                    if (product is not null)
                    {
                        mapper.Map(product, item);
                    }
                }
            }
        }

        return orderResponses;
    }

   
}
