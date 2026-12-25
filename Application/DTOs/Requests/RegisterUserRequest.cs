using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Application.DTOs.Requests
{
    public record class RegisterUserRequest(
        [Required] string Name,
        [Required] string Email,
        [Required] string Password);
}
