using Application.DTOs;

namespace Application.Interfaces;

public interface IItemService
{
    Task<IEnumerable<ItemResponse>> GetAllAsync();

    Task<ItemResponse?> GetByIdAsync(int id);

    Task<ItemResponse> CreateAsync(CreateItemRequest request);

    Task<bool> UpdateAsync(int id, UpdateItemRequest request);

    Task<bool> DeleteAsync(int id);
}