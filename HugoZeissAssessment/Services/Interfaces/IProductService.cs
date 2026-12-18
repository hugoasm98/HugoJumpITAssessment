using HugoZeissAssessment.DbModels.Tables;
using HugoZeissAssessment.DTOs.ApiRequests;

namespace HugoZeissAssessment.Services.Interfaces;

public interface IProductService
{
    Task<Product?> GetByIdAsync(int id);
    Task<Product> CreateAsync(Product product);
    Task<bool> UpdateAsync(int id, Product product);
    Task<Product?> DeleteAsync(int id);
    Task<Product?> AddToStockAsync(int id, int quantity);
    Task<Product?> DecrementStockAsync(int id, int quantity);
    Task<List<Product>> SearchAsync(string? name, int? minQuantity, int? maxQuantity);
}