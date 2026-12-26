namespace BusinessLogicLayer.Dtos;

public record OrderResponse(
    Guid OrderId,
    Guid UserId,
    DateTime OrderDate,
    decimal TotalBill,
    List<OrderItemResponse> OrderItems
    )
{
    public OrderResponse() : this(default, default, default, default, default!)
    {

    }
}
