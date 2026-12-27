using Application.DTOs.Requests;
using Application.DTOs.Responses;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public interface IProductService
    {
        Task<DetailsProductResponseDto> AddAsync(AddProductRequestDto product, CancellationToken ct);
        Task<DetailsProductResponseDto?> GetByIdAsync(Guid id, CancellationToken ct);
        Task DeleteByIdAsync(Guid id, CancellationToken ct);
        Task<DetailsProductResponseDto> UpdateAsync(Guid id, UpdateProductRequestDto product, CancellationToken ct);
    }
}
