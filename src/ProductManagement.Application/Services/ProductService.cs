using AutoMapper;
using ProductManagement.Application.DTOs;
using ProductManagement.Application.Interfaces;
using ProductManagement.Domain.Entities;
using ProductManagement.Domain.Interfaces;

namespace ProductManagement.Application.Services;

public class ProductService(IProductRepository repository, IMapper mapper) : IProductService
{
    public async Task<PagedResult<ProductDto>> GetAllAsync(string? nameFilter, int page, int pageSize)
    {
        var (items, totalCount) = await repository.GetAllAsync(nameFilter, page, pageSize);
        return new PagedResult<ProductDto>
        {
            Items = mapper.Map<IEnumerable<ProductDto>>(items),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<ProductDto?> GetByIdAsync(int id)
    {
        var product = await repository.GetByIdAsync(id);
        return product is null ? null : mapper.Map<ProductDto>(product);
    }

    public async Task<ProductDto> CreateAsync(CreateProductRequest request)
    {
        var product = mapper.Map<Product>(request);
        var created = await repository.CreateAsync(product);
        return mapper.Map<ProductDto>(created);
    }

    public async Task<ProductDto?> UpdateAsync(int id, UpdateProductRequest request)
    {
        var existing = await repository.GetByIdAsync(id);
        if (existing is null) return null;

        mapper.Map(request, existing);
        var updated = await repository.UpdateAsync(existing);
        return mapper.Map<ProductDto>(updated);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await repository.GetByIdAsync(id);
        if (existing is null) return false;

        await repository.DeleteAsync(existing);
        return true;
    }
}
