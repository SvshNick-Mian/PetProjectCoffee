using Application.Common.Exceptions;
using Application.DTOs.Requests;
using Application.DTOs.Responses;
using Application.Interfaces;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    internal class ProductService : IProductService
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<ProductService> _logger;

        public ProductService(IApplicationDbContext context, IMapper mapper, ILogger<ProductService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<DetailsProductResponseDto> AddAsync(AddProductRequestDto product, CancellationToken ct)
        {
            if(product is null)
                throw new BadRequestException("Данные имею значение null");

            var productToDb = new Product(product.Name, product.Description, product.Price, product.Discount, product.QuantityInStock);

            _context.Products.Add(productToDb);
            await _context.SaveChangesAsync(ct);

            _logger.LogInformation("Создан новый товар {ProductId} ({ProductName}) по цене {Price}", 
                productToDb.Id, productToDb.Name, productToDb.Price);

            return _mapper.Map<DetailsProductResponseDto>(productToDb);
        }

        public async Task DeleteByIdAsync(Guid id, CancellationToken ct)
        {
            if(id == Guid.Empty)
                throw new BadRequestException($"Ошибка удаления, id пустой: {id}");

            int deletedRows = await _context.Products
                .Where(p => p.Id == id)
                .ExecuteDeleteAsync(ct);

            if (deletedRows == 0)
                throw new NotFoundException($"Товар с ID {id} не найден");

            _logger.LogInformation("Товар {ProductId} удален из базы данных", id);

        }

        public async Task<DetailsProductResponseDto> GetByIdAsync(Guid id, CancellationToken ct)
        {
            if (id == Guid.Empty)
                throw new BadRequestException($"Ошибка id пустой: {id}");

            var productFromDb = await _context.Products
                .Where(p => p.Id == id)
                .ProjectTo<DetailsProductResponseDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(ct);

            if (productFromDb is null)
                throw new NotFoundException("Продукта с указанным id нет в базе данных");

            return productFromDb;

        }

        public async Task<DetailsProductResponseDto> UpdateAsync(Guid id, UpdateProductRequestDto product, CancellationToken ct)
        {
            if (id == Guid.Empty)
                throw new BadRequestException($"Ошибка id пустой: {id}");

            if(product is null)
                throw new BadRequestException("Данные имеют значение null");

            var productFromDb = await _context.Products.FindAsync([id], ct);

            if (productFromDb is null)
                throw new NotFoundException($"Товар с ID {id} не найден");

            productFromDb.UpdateDetails(product.Name, product.Description, product.Price, product.Discount, product.QuantityInStock);

            await _context.SaveChangesAsync(ct);

            _logger.LogInformation("Товар {ProductId} изменен. цена: {price}, название {name}", id, product.Price, product.Name);

            return _mapper.Map<DetailsProductResponseDto>(productFromDb);
        }
    }
}
