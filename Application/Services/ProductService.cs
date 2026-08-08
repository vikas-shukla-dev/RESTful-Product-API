using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;

namespace Application.Services;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;

    public ProductService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    //public async Task<IEnumerable<ProductResponse>> GetAllAsync()
    //{
    //    var products = await _unitOfWork.Products.GetAllAsync();

    //    return products.Select(MapToResponse);
    //}

    public async Task<PagedResponse<ProductResponse>> GetAllAsync(
    int pageNumber,
    int pageSize)
    {
        if (pageNumber < 1)
            pageNumber = 1;

        if (pageSize < 1)
            pageSize = 10;

        if (pageSize > 100)
            pageSize = 100;

        var result = await _unitOfWork.Products.GetPagedAsync(
            pageNumber,
            pageSize);

        var products = result.Data
            .Select(MapToResponse)
            .ToList();

        var totalPages =
            (int)Math.Ceiling(
                result.TotalRecords / (double)pageSize);

        return new PagedResponse<ProductResponse>
        {
            Data = products,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalRecords = result.TotalRecords,
            TotalPages = totalPages
        };
    }

    public async Task<ProductResponse?> GetByIdAsync(int id)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id);

        return product == null ? null : MapToResponse(product);
    }

    public async Task<ProductResponse> CreateAsync(
        CreateProductRequest request)
    {
        var product = new Product
        {
            ProductName = request.ProductName,
            CreatedBy = request.CreatedBy,
            CreatedOn = DateTime.UtcNow
        };

        await _unitOfWork.Products.AddAsync(product);
        await _unitOfWork.SaveChangesAsync();

        return MapToResponse(product);
    }

    public async Task<bool> UpdateAsync(
        int id,
        UpdateProductRequest request)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id);

        if (product == null)
            return false;

        product.ProductName = request.ProductName;
        product.ModifiedBy = request.ModifiedBy;
        product.ModifiedOn = DateTime.UtcNow;

        _unitOfWork.Products.Update(product);

        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id);

        if (product == null)
            return false;

        _unitOfWork.Products.Delete(product);

        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    private static ProductResponse MapToResponse(Product product)
    {
        return new ProductResponse
        {
            Id = product.Id,
            ProductName = product.ProductName,
            CreatedBy = product.CreatedBy,
            CreatedOn = product.CreatedOn,
            ModifiedBy = product.ModifiedBy,
            ModifiedOn = product.ModifiedOn
        };
    }
}