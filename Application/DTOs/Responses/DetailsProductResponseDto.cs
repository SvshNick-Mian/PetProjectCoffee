using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Application.DTOs.Responses
{
    public record DetailsProductResponseDto(
        Guid Id,
        string Name,
        string Description,
        decimal Price,
        decimal Discount,
        int QuantityInStock);
}
