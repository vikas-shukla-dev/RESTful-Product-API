using Domain.Entities;

namespace Application.Interfaces;

public interface IItemRepository : IGenericRepository<Item>
{
    Task<IEnumerable<Item>> GetAllWithProductAsync();

    Task<Item?> GetByIdWithProductAsync(int id);
}