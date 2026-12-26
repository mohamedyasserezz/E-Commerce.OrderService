using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogicLayer.Dtos
{
    public record OrderAddRequest(
        Guid UserId,
        DateTime OrderDate,
        List<OrderItemAddRequest> OrderItems
        )
    {
        public OrderAddRequest() : this(default, default, default!)
        {
            
        }
    }
}
