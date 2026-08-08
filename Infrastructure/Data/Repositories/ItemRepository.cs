using Application.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data.Repositories;

public class ItemRepository : GenericRepository<Item>, IItemRepository
{
    private readonly ApplicationDbContext _context;

    public ItemRepository(ApplicationDbContext context)
        : base(context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Item>> GetAllWithProductAsync()
    {
        return await _context.Items
            .AsNoTracking()
            .Include(x => x.Product)
            .ToListAsync();
    }

    public async Task<Item?> GetByIdWithProductAsync(int id)
    {
        return await _context.Items
            .AsNoTracking()
            .Include(x => x.Product)
            .FirstOrDefaultAsync(x => x.Id == id);
    }
}