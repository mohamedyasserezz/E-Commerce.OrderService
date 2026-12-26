using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogicLayer.Dtos;

public record ProductDto(
     Guid ProductId,
     string ProductName,
     string Category,
     int QuantityInStock,
     double UnitPrice
    );
