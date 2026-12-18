using Microsoft.EntityFrameworkCore;
using HugoZeissAssessment.Data;
using HugoZeissAssessment.DbModels.Tables;
using HugoZeissAssessment.DTOs.ApiRequests;
using HugoZeissAssessment.Services.Interfaces;

namespace HugoZeissAssessment.Services;

public class ProductService : IProductService
{
    private readonly AppDbContext _context;

    public ProductService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Product>> SearchAsync(string? name = null, int? minQuantity = null, int? maxQuantity = null)
    {
        var query = _context.Product.AsQueryable();
        if (name != null && !name.IsWhiteSpace())
            query = query.Where(p => p.Name.Contains(name));
        if (minQuantity != null)
            query = query.Where(p => p.Quantity >= minQuantity);
        if (maxQuantity != null)
            query = query.Where(p => p.Quantity <= maxQuantity);

        return await query.ToListAsync();
    }
    
    public async Task<List<Product>> CheckStock(string? name)
    {
        var query = _context.Product.AsQueryable();
        if (name != null && !name.IsWhiteSpace())
            query = query.Where(p => p.Name.Contains(name));
        return await query.ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _context.Product
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Product> CreateAsync(Product product)
    {
        await _context.Product.AddAsync(product);

        return product;
    }

    public async Task<bool> UpdateAsync(int id, Product product)
    {
        var existingProduct = await GetByIdAsync(id);

        if (existingProduct == null)
            return false;

        existingProduct.Name = product.Name;
        existingProduct.Quantity = product.Quantity;
        
        return true;
    }

    public async Task<Product?> DeleteAsync(int id)
    {
        var product = await GetByIdAsync(id);

        if (product == null)
            return null;

        _context.Product.Remove(product);
        
        return product;
    }
    
    public async Task<Product?> AddToStockAsync(int id, int quantity)
    {
        var product = await GetByIdAsync(id);

        if (product == null)
            return null;

        product.Quantity += quantity;
        
        return product;
    }

    public async Task<Product?> DecrementStockAsync(int id, int quantity)
    {
        var product = await GetByIdAsync(id);

        if (product == null)
            return null;

        product.Quantity -= quantity;
        
        return product;
    }
}