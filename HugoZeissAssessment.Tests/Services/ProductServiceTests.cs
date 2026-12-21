using HugoZeissAssessment.Data;
using HugoZeissAssessment.DbModels.Tables;
using HugoZeissAssessment.Services;
using HugoZeissAssessment.Tests.Helpers;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HugoZeissAssessment.Tests.Services;

public class ProductServiceTests : IAsyncLifetime
{
    private TestDbContextFactory _factory = null!;
    private ProductService _service = null!;
    private AppDbContext _context = null!;

    public async Task InitializeAsync()
    {
        _factory = new TestDbContextFactory();
        _context = _factory.Context;

        await _context.Database.MigrateAsync();

        _service = new ProductService(_context);
    }

    public Task DisposeAsync()
    {
        _factory.Dispose();
        return Task.CompletedTask;
    }

    private async Task<List<Product>> SeedProducts()
    {
        var products = new List<Product>
        {
            new(10, "Banana"),
            new(20, "Laptop")
        };

        _context.Product.AddRange(products);
        await _context.SaveChangesAsync();

        return products;
    }

    [Fact]
    public async Task SearchAsync_WithoutFilters_ReturnsAllProducts()
    {
        await SeedProducts();

        var result = await _service.SearchAsync();

        Assert.Equal(2, result.Count);
    }
    
    [Fact]
    public async Task SearchAsync_WithPartialName_ReturnsMatchingProducts()
    {
        await SeedProducts();

        var result = await _service.SearchAsync("Ban");

        Assert.Single(result);
        Assert.Equal("Banana", result[0].Name);
    }
    
    [Fact]
    public async Task SearchAsync_WithMinimumQuantity_ReturnsMatchingProducts()
    {
        await SeedProducts();

        var result = await _service.SearchAsync(minQuantity: 15);

        Assert.Single(result);
        Assert.Equal("Laptop", result[0].Name);
    }
    
    [Fact]
    public async Task SearchAsync_WithMaximumQuantity_ReturnsMatchingProducts()
    {
        await SeedProducts();

        var result = await _service.SearchAsync(maxQuantity: 15);

        Assert.Single(result);
        Assert.Equal("Banana", result[0].Name);
    }
    
    [Fact]
    public async Task SearchAsync_WithCombinedFilters_ReturnsMatchingProducts()
    {
        await SeedProducts();

        var result = await _service.SearchAsync("a", 10, 15);

        Assert.Single(result);
        Assert.Equal("Banana", result[0].Name);
    }
    
    [Fact]
    public async Task GetByIdAsync_WithExistingId_ReturnsProduct()
    {
        var products = await SeedProducts();

        var result = await _service.GetByIdAsync(products[0].Id);

        Assert.NotNull(result);
        Assert.Equal("Banana", result.Name);
    }

    [Fact]
    public async Task GetByIdAsync_WithNonExistingId_ReturnsNull()
    {
        var result = await _service.GetByIdAsync(int.MaxValue);

        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_AddsProductAndGeneratesId()
    {
        var product = new Product(15, "Keyboard");

        var result = await _service.CreateAsync(product);

        await _context.SaveChangesAsync();

        Assert.NotNull(result);
        Assert.InRange(result.Id, 100000, 999999);

        var savedProduct = await _service.GetByIdAsync(result.Id);

        Assert.NotNull(savedProduct);
        Assert.Equal("Keyboard", savedProduct.Name);
        Assert.Equal(15, savedProduct.Quantity);
    }

    [Fact]
    public async Task CreateAsync_GeneratesUniqueIds()
    {
        var product1 = new Product(10, "Keyboard");
        var product2 = new Product(20, "Mouse");

        await _service.CreateAsync(product1);
        await _service.CreateAsync(product2);

        await _context.SaveChangesAsync();

        Assert.InRange(product1.Id, 100000, 999999);
        Assert.InRange(product2.Id, 100000, 999999);
        Assert.NotEqual(product1.Id, product2.Id);
    }

    [Fact]
    public async Task UpdateAsync_WithExistingId_UpdatesProduct()
    {
        var products = await SeedProducts();
        var product = new Product(50, "Updated Banana");

        var result = await _service.UpdateAsync(products[0].Id, product);

        await _context.SaveChangesAsync();

        Assert.True(result);

        var updatedProduct = await _service.GetByIdAsync(products[0].Id);

        Assert.NotNull(updatedProduct);
        Assert.Equal("Updated Banana", updatedProduct.Name);
        Assert.Equal(50, updatedProduct.Quantity);
    }

    [Fact]
    public async Task UpdateAsync_WithNonExistingId_ReturnsFalse()
    {
        var product = new Product(50, "Updated Banana");

        var result = await _service.UpdateAsync(int.MaxValue, product);

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteAsync_WithExistingId_DeletesProduct()
    {
        var products = await SeedProducts();
        var productId = products[0].Id;

        var result = await _service.DeleteAsync(productId);

        await _context.SaveChangesAsync();

        Assert.NotNull(result);
        Assert.Equal(productId, result.Id);

        var deletedProduct = await _service.GetByIdAsync(productId);

        Assert.Null(deletedProduct);
    }

    [Fact]
    public async Task DeleteAsync_WithNonExistingId_ReturnsNull()
    {
        var result = await _service.DeleteAsync(int.MaxValue);

        Assert.Null(result);
    }

    [Fact]
    public async Task AddToStockAsync_WithExistingId_IncreasesQuantity()
    {
        var products = await SeedProducts();
        var product = products[0];

        var result = await _service.AddToStockAsync(product.Id, 5);

        await _context.SaveChangesAsync();

        Assert.NotNull(result);
        Assert.Equal(15, result.Quantity);
    }

    [Fact]
    public async Task AddToStockAsync_WithNonExistingId_ReturnsNull()
    {
        var result = await _service.AddToStockAsync(int.MaxValue, 5);

        Assert.Null(result);
    }

    [Fact]
    public async Task DecrementStockAsync_WithExistingId_DecreasesQuantity()
    {
        var products = await SeedProducts();
        var product = products[0];

        var result = await _service.DecrementStockAsync(product.Id, 5);

        await _context.SaveChangesAsync();

        Assert.NotNull(result);
        Assert.Equal(5, result.Quantity);
    }

    [Fact]
    public async Task DecrementStockAsync_WithNonExistingId_ReturnsNull()
    {
        var result = await _service.DecrementStockAsync(int.MaxValue, 5);

        Assert.Null(result);
    }
}