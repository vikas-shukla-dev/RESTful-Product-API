using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;

namespace Application.Services;

public class ItemService : IItemService
{
    private readonly IUnitOfWork _unitOfWork;

    public ItemService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<ItemResponse>> GetAllAsync()
    {
        var items = await _unitOfWork.Items.GetAllAsync();

        return items.Select(MapToResponse);
    }

    public async Task<ItemResponse?> GetByIdAsync(int id)
    {
        var item = await _unitOfWork.Items.GetByIdAsync(id);

        return item == null ? null : MapToResponse(item);
    }

    public async Task<ItemResponse> CreateAsync(
        CreateItemRequest request)
    {
        // Check Product exists
        var product = await _unitOfWork.Products
            .GetByIdAsync(request.ProductId);

        if (product == null)
        {
            throw new KeyNotFoundException(
                $"Product with Id {request.ProductId} not found.");
        }

        var item = new Item
        {
            ProductId = request.ProductId,
            Quantity = request.Quantity
        };

        await _unitOfWork.Items.AddAsync(item);

        await _unitOfWork.SaveChangesAsync();

        // Get item again so Product navigation property is loaded
        var createdItem = await _unitOfWork.Items
            .GetByIdAsync(item.Id);

        return MapToResponse(createdItem!);
    }

    public async Task<bool> UpdateAsync(
        int id,
        UpdateItemRequest request)
    {
        var item = await _unitOfWork.Items.GetByIdAsync(id);

        if (item == null)
            return false;

        item.Quantity = request.Quantity;

        _unitOfWork.Items.Update(item);

        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var item = await _unitOfWork.Items.GetByIdAsync(id);

        if (item == null)
            return false;

        _unitOfWork.Items.Delete(item);

        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    private static ItemResponse MapToResponse(Item item)
    {
        return new ItemResponse
        {
            Id = item.Id,
            ProductId = item.ProductId,
            ProductName = item.Product?.ProductName ?? string.Empty,
            Quantity = item.Quantity
        };
    }
}