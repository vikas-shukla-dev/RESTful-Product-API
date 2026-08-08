using Application.DTOs;

namespace Application.Interfaces;

public interface IProductService
{
    //Task<IEnumerable<ProductResponse>> GetAllAsync();

    Task<PagedResponse<ProductResponse>> GetAllAsync(
    int pageNumber,
    int pageSize);

    Task<ProductResponse?> GetByIdAsync(int id);

    Task<ProductResponse> CreateAsync(CreateProductRequest request);

    Task<bool> UpdateAsync(int id, UpdateProductRequest request);

    Task<bool> DeleteAsync(int id);
}