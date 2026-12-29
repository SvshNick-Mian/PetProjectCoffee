using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Application.DTOs.Requests
{
    public record class RegisterUserRequest(
        [Required] [MaxLength(100)] string Name,
        [Required] [MaxLength(255)] [EmailAddress] string Email,
        [Required] [MinLength(5)] string Password);
}
