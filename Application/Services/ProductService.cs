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

        public ProductService(IApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<DetailsProductResponseDto> AddAsync(AddProductRequestDto product, CancellationToken ct)
        {
            if(product is null)
                throw new ArgumentNullException(nameof(product), "Данные имею значение null");

            var productToDb = new Product(product.Name, product.Description, product.Price, product.Discount, product.QuantityInStock);

            _context.Products.Add(productToDb);
            await _context.SaveChangesAsync(ct);


            return _mapper.Map<DetailsProductResponseDto>(productToDb);
        }

        public async Task DeleteByIdAsync(Guid id, CancellationToken ct)
        {
            if(id == Guid.Empty)
                throw new ArgumentException($"Ошибка удаления, id пустой: {id}", nameof(id));

            int deletedRows = await _context.Products
                .Where(p => p.Id == id)
                .ExecuteDeleteAsync(ct);

            if (deletedRows == 0)
                throw new NotFoundException($"Товар с ID {id} не найден");

        }

        public async Task<DetailsProductResponseDto?> GetByIdAsync(Guid id, CancellationToken ct)
        {
            if (id == Guid.Empty)
                throw new ArgumentException($"Ошибка id пустой: {id}", nameof(id));

            return await _context.Products
                .Where(p => p.Id == id)
                .ProjectTo<DetailsProductResponseDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(ct);

        }

        public async Task<DetailsProductResponseDto> UpdateAsync(Guid id, UpdateProductRequestDto product, CancellationToken ct)
        {
            if (id == Guid.Empty)
                throw new ArgumentException($"Ошибка id пустой: {id}", nameof(id));

            if(product is null)
                throw new ArgumentNullException(nameof(product), "Данные имеют значение null");

            var productFromDb = await _context.Products.FindAsync([id], ct);

            if (productFromDb is null)
                throw new NotFoundException($"Товар с ID {id} не найден");

            productFromDb.UpdateDetails(product.Name, product.Description, product.Price, product.Discount, product.QuantityInStock);

            await _context.SaveChangesAsync(ct);

            return _mapper.Map<DetailsProductResponseDto>(productFromDb);
        }
    }
}
