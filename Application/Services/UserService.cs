using Application.Common;
using Application.DTOs.Requests;
using Application.DTOs.Responses;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Application.Common.Exceptions;
using Microsoft.Extensions.Logging;

namespace Application.Services
{
    internal class UserService : IUserService
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtService _jwtService;
        private readonly ILogger<UserService> _logger;

        public UserService(IApplicationDbContext context, IMapper mapper, IPasswordHasher passwordHasher, IJwtService jwtService, ILogger<UserService> logger)
        {
            _context = context;
            _mapper = mapper;
            _passwordHasher = passwordHasher;
            _jwtService = jwtService;
            _logger = logger;
        }

        public async Task<AuthResponseDto> LoginAsync(LoginUserRequest loginUser, CancellationToken ct)
        {
            if(loginUser is null) 
                throw new BadRequestException("Ошибка входа, данные имеют значение null");

            var userFromDb = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email.Trim().ToLower() == loginUser.Email, ct);

            if (userFromDb is null || !_passwordHasher.Verify(loginUser.Password, userFromDb.PasswordHash))
            {
                throw new Common.Exceptions.UnauthorizedException("Неверный email или пароль.");
            }

            var jwtToken = _jwtService.GenerateToken(userFromDb);

            _logger.LogInformation("Пользователь {LoggedInUserId} ({Email}) успешно вошел в систему", userFromDb.Id, userFromDb.Email);

            return new AuthResponseDto(jwtToken, userFromDb.Id, userFromDb.Name, userFromDb.Email, userFromDb.Balance, userFromDb.Discount, userFromDb.Role);
        }

        public async Task<UserDetailsResponse> RegisterAsync(RegisterUserRequest registerUser, CancellationToken ct)
        {
            if(registerUser is null)
                throw new BadRequestException("Ошибка регистрации, данные имеют значение null");

            var normalizedEmail = registerUser.Email.Trim().ToLowerInvariant();

            var emailExists = await _context.Users
                .AnyAsync(u => u.Email == normalizedEmail, ct);

            if (emailExists)
                throw new ConflictException("Пользователь с таким Email уже существует.");

            var hashPassword = _passwordHasher.Hash(registerUser.Password);

            var userToDb = new User(registerUser.Name, normalizedEmail, hashPassword, Role.User);

            _context.Users.Add(userToDb);
            await _context.SaveChangesAsync(ct);

            _logger.LogInformation("Пользователь {UserId} ({Email}) успешно зарегистрирован", userToDb.Id, userToDb.Email);

            return _mapper.Map<UserDetailsResponse>(userToDb);
        }
    }
}
