using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Application.DTOs.Requests
{
    public record class LoginUserRequest(
        [Required] [MaxLength(100)] [EmailAddress] string Email,
        [Required] [MinLength(5)] string Password);
}
