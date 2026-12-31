using Application.Common.Exceptions;
using Application.DTOs.Requests;
using Application.Services;
using AutoMapper;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.Data.Sqlite;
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
    public class ProductServiceTests : IDisposable
    {
        private readonly SqliteConnection _connection;
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper = MapperFactory.Create();
        private readonly ILogger<ProductService> _logger = NullLogger<ProductService>.Instance;

        private readonly ProductService _productService;

        public ProductServiceTests()
        {
            _connection = new SqliteConnection("DataSource=:memory:");
            _connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(_connection)
                .Options;

            _context = new ApplicationDbContext(options);
            _context.Database.EnsureCreated();

            _productService = new ProductService(_context, _mapper, _logger);

        }
        [Fact]
        public async Task AddAsync_WhenRequestIsNull_ThrowBadRequestException()
        {
            await Assert.ThrowsAsync<BadRequestException>(() =>
            _productService.AddAsync(null!, CancellationToken.None));
        }
        [Fact]
        public async Task AddAsync_WhenValid_ReturnsDetailsProductResponseDto()
        {
            var request = new AddProductRequestDto("Латте", "Обжигающий вкус кофе, с тонкими нотами...", 250m, 0m, 50);

            var result = await _productService.AddAsync(request, CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal("Латте", result.Name);
            Assert.Equal("Обжигающий вкус кофе, с тонкими нотами...", result.Description);
            Assert.Equal(250m, result.Price);
            Assert.Equal(0m, result.Discount);
            Assert.Equal(50, result.QuantityInStock);
        }


        [Fact]
        public async Task DeleteByIdAsync_WhenIdIsEmpty_ThrowBadRequestException()
        {
            await Assert.ThrowsAsync<BadRequestException>(() =>
            _productService.DeleteByIdAsync(Guid.Empty, CancellationToken.None));
        }
        [Fact]
        public async Task DeleteByIdAsync_WhenProductNotFound_ThrowNotFoundException()
        {
            await Assert.ThrowsAsync<NotFoundException>(() =>
            _productService.DeleteByIdAsync(Guid.NewGuid(), CancellationToken.None));
        }
        [Fact]
        public async Task DeleteByIdAsync_WhenProductExists_DeletesProduct()
        {
            var product = new Product("Латте", "Обжигающий вкус кофе, с тонкими нотами...", 250m, 0m, 50);
            _context.Products.Add(product);
            await _context.SaveChangesAsync(CancellationToken.None);

            await _productService.DeleteByIdAsync(product.Id, CancellationToken.None);

            var productInDb = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == product.Id, CancellationToken.None);

            Assert.Null(productInDb);
        }

        [Fact]
        public async Task UpdateAsync_WhenIdIsEmpty_ThrowBadRequestException()
        {
            var request = new UpdateProductRequestDto("Латте", "Обжигающий вкус кофе, с тонкими нотами...", 250m, 0m, 50);

            await Assert.ThrowsAsync<BadRequestException>(() =>
            _productService.UpdateAsync(Guid.Empty, request, CancellationToken.None));
        }
        [Fact]
        public async Task UpdateAsync_WhenRequestIsNull_ThrowBadRequestException()
        {
            await Assert.ThrowsAsync<BadRequestException>(() =>
            _productService.UpdateAsync(Guid.NewGuid(), null!, CancellationToken.None));
        }
        [Fact]
        public async Task UpdateAsync_WhenProductNotFound_ThrowNotFoundException()
        {
            var request = new UpdateProductRequestDto("Латте", "Обжигающий вкус кофе, с тонкими нотами...", 250m, 0m, 50);

            await Assert.ThrowsAsync<NotFoundException>(() =>
            _productService.UpdateAsync(Guid.NewGuid(), request, CancellationToken.None));
        }
        [Fact]
        public async Task UpdateAsync_WhenValid_ReturnDetailsProductResponseDto()
        {
            var product = new Product("Латте", "Обжигающий вкус кофе, с тонкими нотами...", 250m, 0m, 50);
            _context.Products.Add(product);
            await _context.SaveChangesAsync(CancellationToken.None);
            var request = new UpdateProductRequestDto("Латте", "Обжигающий вкус кофе, с тонкими нотами...", 450m, 5m, 20);


            var result = await _productService.UpdateAsync(product.Id, request, CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal("Латте", result.Name);
            Assert.Equal("Обжигающий вкус кофе, с тонкими нотами...", result.Description);
            Assert.Equal(450m, result.Price);
            Assert.Equal(5m, result.Discount);
            Assert.Equal(20, result.QuantityInStock);
        }

        [Fact]
        public async Task GetByIdAsync_WhenIdIsEmpty_ThrowBadRequestException()
        {
            await Assert.ThrowsAsync<BadRequestException>(() =>
            _productService.GetByIdAsync(Guid.Empty, CancellationToken.None));
        }
        [Fact]
        public async Task GetByIdAsync_WhenProductNotFound_ThrowNotFoundException()
        {
            await Assert.ThrowsAsync<NotFoundException>(() =>
            _productService.GetByIdAsync(Guid.NewGuid(), CancellationToken.None));
        }

        [Fact]
        public async Task GetByIdAsync_WhenValid_ReturnDetailsProductResponseDto()
        {
            var product = new Product("Латте", "Обжигающий вкус кофе, с тонкими нотами...", 250m, 0m, 50);
            _context.Products.Add(product);
            await _context.SaveChangesAsync(CancellationToken.None);

            var result = await _productService.GetByIdAsync(product.Id, CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal("Латте", result.Name);
            Assert.Equal("Обжигающий вкус кофе, с тонкими нотами...", result.Description);
            Assert.Equal(250m, result.Price);
            Assert.Equal(0m, result.Discount);
            Assert.Equal(50, result.QuantityInStock);
        }

        public void Dispose()
        {
            _context.Dispose();
            _connection.Dispose();
        }
    }
}
