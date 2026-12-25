using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.Responses
{
    public record class UserDetailsResponse(
        Guid Id,
        string Name,
        string Email,
        decimal Balance,
        decimal Discount);
}
