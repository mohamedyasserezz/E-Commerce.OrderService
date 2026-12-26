using BusinessLogicLayer.Dtos;
using FluentValidation;

namespace BusinessLogicLayer.Validators;

public class OrderAddRequestValidator : AbstractValidator<OrderAddRequest>
{
    public OrderAddRequestValidator()
    {
        RuleFor(order => order.UserId)
            .NotEmpty().WithMessage("UserId is required.");

        RuleFor(order => order.OrderDate)
            .NotEmpty().WithMessage("OrderDate is required.");

        RuleFor(order => order.OrderItems)
        .NotEmpty().WithMessage("OrderItems cannot be empty.");
    }
}
