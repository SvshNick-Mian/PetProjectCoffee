using Application.Common.Exceptions;
using Application.DTOs.Requests;
using Application.Interfaces;
using Application.Services;
using AutoMapper;
using Castle.Core.Logging;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using PetProjectCoffe.Tests.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace PetProjectCoffe.Tests.Application.Services
{
    public class UserServiceTests : IDisposable
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper = MapperFactory.Create();
        private readonly Mock<IPasswordHasher> _passwordHasherMock = new();
        private readonly Mock<IJwtService> _jwtServiceMock = new();
        private readonly ILogger<UserService> _logger = NullLogger<UserService>.Instance;

        private readonly UserService _userService;

        public UserServiceTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ApplicationDbContext(options);

            _userService = new UserService(
                _context, 
                _mapper,
                _passwordHasherMock.Object,
                _jwtServiceMock.Object,
                _logger
                );
        }

        [Fact]
        public async Task LoginAsync_WhenRequestIsNull_ThrowsBadRequestException()
        {
            await Assert.ThrowsAsync<BadRequestException>(() =>
            _userService.LoginAsync(null!, CancellationToken.None));
        }
        [Fact]
        public async Task LoginAsync_WhenNotFound_ThrowsUnauthorizedException()
        {
            var userRequest = new LoginUserRequest("myEmail@mail.com", "MyPassword");

            await Assert.ThrowsAsync<UnauthorizedException>(() =>
            _userService.LoginAsync(userRequest, CancellationToken.None));
        }
        [Fact]
        public async Task LoginAsync_WhenPasswordWrong_ThrowsUnauthorizedException()
        {
            string storedHash = "hashed_password";
            var userRequest = new LoginUserRequest("myEmail@mail.com", "WrongPassword");

            _context.Users.Add(new User("Petr", userRequest.Email, storedHash));
            await _context.SaveChangesAsync(CancellationToken.None);

            _passwordHasherMock
                .Setup(h => h.Verify("WrongPassword", "hashed_password"))
                .Returns(false);


            await Assert.ThrowsAsync<UnauthorizedException>(() =>
            _userService.LoginAsync(userRequest, CancellationToken.None));

            _jwtServiceMock.Verify(j => j.GenerateToken(It.IsAny<User>()), Times.Never);

        }
        [Fact]
        public async Task LoginAsync_WhenValid_ReturnsAuthResponseDto()
        {
            var user = new User("Ivan", "test@mail.com", "hashed_pass", Role.User);

            _context.Users.Add(user);
            await _context.SaveChangesAsync(CancellationToken.None);


            var userRequest = new LoginUserRequest("TEst@MAIl.com", "pass");

            _passwordHasherMock
                .Setup(h => h.Verify("pass", "hashed_pass"))
                .Returns(true);

            _jwtServiceMock
                .Setup(j => j.GenerateToken(It.IsAny<User>()))
                .Returns("fake-jwt");

            var result = await _userService.LoginAsync(userRequest, CancellationToken.None);


            Assert.NotNull(result);
            Assert.Equal("fake-jwt", result.Token);
            Assert.Equal(user.Id, result.Id);
            Assert.Equal("Ivan", result.Name);
            Assert.Equal("test@mail.com", result.Email);
            Assert.Equal(0m, result.Balance);
            Assert.Equal(0m, result.Discount);
        }
        [Fact]
        public async Task RegisterAsync_WhenRequestIsNull_ThrowsBadRequestException()
        {
            await Assert.ThrowsAsync<BadRequestException>(() => 
            _userService.RegisterAsync(null!, CancellationToken.None));
        }
        [Fact]
        public async Task RegisterAsync_WhenEmailIsTaken_ThrowsConflictException()
        {
            var user = new User("Вася", "mymail@mail.com", "passHash");

            var request = new RegisterUserRequest("Петя", "myMAIL@mail.com", "pass");

            _context.Users.Add(user);
            await _context.SaveChangesAsync(CancellationToken.None);



            await Assert.ThrowsAsync<ConflictException>(() =>
            _userService.RegisterAsync(request, CancellationToken.None));
        }
        [Fact]
        public async Task RegisterAsync_WhenValid_ReturnsUserDetailsResponse()
        {
            var user = new User("Вася", "mymail@mail.com", "passHash");

            var request = new RegisterUserRequest("Петя", "Vasya@mail.com", "pass");

            _context.Users.Add(user);
            await _context.SaveChangesAsync(CancellationToken.None);


            _passwordHasherMock
                .Setup(h => h.Hash("pass"))
                .Returns("hashPassword");


            var result = await _userService.RegisterAsync(request, CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal("Петя", result.Name);
            Assert.Equal("vasya@mail.com", result.Email);
            Assert.Equal(0m, result.Discount);
            Assert.Equal(0m, result.Balance);
        }
        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
