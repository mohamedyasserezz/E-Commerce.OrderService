using FluentValidation;
using BusinessLogicLayer.Dtos;

namespace BusinessLogicLayer.Validators;

public class OrderUpdateRequestValidator : AbstractValidator<OrderUpdateRequest>
{
    public OrderUpdateRequestValidator()
    {
        RuleFor(o => o.OrderId)
            .NotEmpty().WithMessage("OrderId is required.");

        RuleFor(order => order.UserId)
            .NotEmpty().WithMessage("UserId is required.");

        RuleFor(order => order.OrderDate)
            .NotEmpty().WithMessage("OrderDate is required.");

        RuleFor(order => order.OrderItems)
        .NotEmpty().WithMessage("OrderItems cannot be empty.");

    }
}
