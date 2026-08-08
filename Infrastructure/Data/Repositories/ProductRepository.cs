using Application.Interfaces;
using Domain.Entities;

namespace Infrastructure.Data.Repositories;

public class ProductRepository
    : GenericRepository<Product>, IProductRepository
{
    public ProductRepository(ApplicationDbContext context)
        : base(context)
    {
    }
}