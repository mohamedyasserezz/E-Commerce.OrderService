using FluentValidation;
using BusinessLogicLayer.Dtos;
namespace BusinessLogicLayer.Validators;

public class OrderItemUpdateRequestValidator : AbstractValidator<OrderItemUpdateRequest>
{
    public OrderItemUpdateRequestValidator()
    {
        RuleFor(item => item.ProductId)
            .NotEmpty().WithMessage("ProductId is required.");

        RuleFor(item => item.UnitPrice)
            .NotEmpty().WithMessage("UnitPrice is required.")
            .GreaterThan(0).WithMessage("UnitPrice must be greater than 0.");

        RuleFor(item => item.Quantity)
            .NotEmpty().WithMessage("Quantity is required.")
            .GreaterThan(0).WithMessage("Quantity must be greater than 0.");
    }
}
