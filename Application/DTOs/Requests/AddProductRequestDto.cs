using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Application.DTOs.Requests
{
    public record class AddProductRequestDto(
        [Required] [MaxLength(100)] string Name,
        [Required] [MaxLength(500)] string Description,
        [Required] [Range(0.01, 1000000)] decimal Price,
        [Required] [Range(1, 100)] decimal Discount,
        [Required] [Range(0, int.MaxValue)] int QuantityInStock);
}
