using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.Responses
{
    public record AuthResponseDto(
        string Token,
        Guid Id,
        string Name,
        string Email,
        decimal Balance,
        decimal Discount,
        Role Role
    );
}
