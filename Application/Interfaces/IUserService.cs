using Application.DTOs.Requests;
using Application.DTOs.Responses;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public interface IUserService
    {
        Task<UserDetailsResponse> RegisterAsync(RegisterUserRequest registerUser, CancellationToken ct);
        Task<AuthResponseDto> LoginAsync(LoginUserRequest loginUser, CancellationToken ct);


    }
}
