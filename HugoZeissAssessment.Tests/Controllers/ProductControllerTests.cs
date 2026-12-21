
using HugoZeissAssessment.Controllers;
using HugoZeissAssessment.Data;
using HugoZeissAssessment.DbModels.Tables;
using HugoZeissAssessment.DTOs.ApiResponses;
using HugoZeissAssessment.Services;
using HugoZeissAssessment.Tests.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HugoZeissAssessment.Tests.Controllers;

public class ProductControllerTests : IAsyncLifetime
{
    private TestDbContextFactory _factory = null!;
    private AppDbContext _context = null!;
    private ProductService _service = null!;
    private ProductController _controller = null!;

    public async Task InitializeAsync()
    {
        _factory = new TestDbContextFactory();
        _context = _factory.Context;

        await _context.Database.MigrateAsync();

        _service = new ProductService(_context);
        _controller = new ProductController(_context, _service);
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

    // GET PRODUCTS

    [Fact]
    public async Task GetProducts_ReturnsAllProducts()
    {
        await SeedProducts();

        var result = await _controller.GetProducts();

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<ApiResGetProducts>(okResult.Value);

        Assert.Equal(2, response.Products.Count);
    }

    [Fact]
    public async Task GetProducts_WithoutProducts_ReturnsEmptyCollection()
    {
        var result = await _controller.GetProducts();

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<ApiResGetProducts>(okResult.Value);

        Assert.Empty(response.Products);
    }

    // CREATE PRODUCT

    [Fact]
    public async Task CreateProduct_CreatesProductAndReturnsGeneratedId()
    {
        var product = new Product(15, "Keyboard");

        var result = await _controller.CreateProduct(product);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<ApiResGetProduct>(okResult.Value);

        Assert.NotNull(response.Product);
        Assert.InRange(response.Product.Id, 100000, 999999);
        Assert.Equal("Keyboard", response.Product.Name);
        Assert.Equal(15, response.Product.Quantity);

        var savedProduct = await _context.Product
            .FirstOrDefaultAsync(p => p.Id == response.Product.Id);

        Assert.NotNull(savedProduct);
    }

    // GET PRODUCT BY ID

    [Fact]
    public async Task GetProduct_WithExistingId_ReturnsProduct()
    {
        var products = await SeedProducts();

        var result = await _controller.GetProduct(products[0].Id);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<ApiResGetProduct>(okResult.Value);

        Assert.Equal("Banana", response.Product.Name);
    }

    [Fact]
    public async Task GetProduct_WithNonExistingId_ReturnsNotFound()
    {
        var result = await _controller.GetProduct(int.MaxValue);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    // UPDATE PRODUCT

    [Fact]
    public async Task UpdateProduct_WithExistingId_UpdatesProduct()
    {
        var products = await SeedProducts();
        var product = new Product(50, "Updated Banana");

        var result = await _controller.UpdateProduct(products[0].Id, product);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<ApiResGetProduct>(okResult.Value);

        Assert.Equal("Updated Banana", response.Product.Name);
        Assert.Equal(50, response.Product.Quantity);

        var updatedProduct = await _context.Product
            .FirstOrDefaultAsync(p => p.Id == products[0].Id);

        Assert.NotNull(updatedProduct);
        Assert.Equal("Updated Banana", updatedProduct.Name);
        Assert.Equal(50, updatedProduct.Quantity);
    }

    [Fact]
    public async Task UpdateProduct_WithNonExistingId_ReturnsNotFound()
    {
        var product = new Product(50, "Updated Banana");

        var result = await _controller.UpdateProduct(int.MaxValue, product);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    // DELETE PRODUCT

    [Fact]
    public async Task DeleteProduct_WithExistingId_DeletesProduct()
    {
        var products = await SeedProducts();
        var productId = products[0].Id;

        var result = await _controller.DeleteProduct(productId);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<ApiResGetProduct>(okResult.Value);

        Assert.Equal(productId, response.Product.Id);

        var deletedProduct = await _context.Product
            .FirstOrDefaultAsync(p => p.Id == productId);

        Assert.Null(deletedProduct);
    }

    [Fact]
    public async Task DeleteProduct_WithNonExistingId_ReturnsNotFound()
    {
        var result = await _controller.DeleteProduct(int.MaxValue);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    // DECREMENT STOCK

    [Fact]
    public async Task UpdateDecrementStock_WithExistingId_DecreasesQuantity()
    {
        var products = await SeedProducts();
        var productId = products[0].Id;

        var result = await _controller.UpdateDecrementStock(productId, 5);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<ApiResGetProduct>(okResult.Value);

        Assert.Equal(5, response.Product.Quantity);

        var updatedProduct = await _context.Product
            .FirstOrDefaultAsync(p => p.Id == productId);

        Assert.NotNull(updatedProduct);
        Assert.Equal(5, updatedProduct.Quantity);
    }

    [Fact]
    public async Task UpdateDecrementStock_WithNonExistingId_ReturnsNotFound()
    {
        var result = await _controller.UpdateDecrementStock(int.MaxValue, 5);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    // ADD TO STOCK

    [Fact]
    public async Task UpdateAddToStock_WithExistingId_IncreasesQuantity()
    {
        var products = await SeedProducts();
        var productId = products[0].Id;

        var result = await _controller.UpdateAddToStock(productId, 5);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<ApiResGetProduct>(okResult.Value);

        Assert.Equal(15, response.Product.Quantity);

        var updatedProduct = await _context.Product
            .FirstOrDefaultAsync(p => p.Id == productId);

        Assert.NotNull(updatedProduct);
        Assert.Equal(15, updatedProduct.Quantity);
    }

    [Fact]
    public async Task UpdateAddToStock_WithNonExistingId_ReturnsNotFound()
    {
        var result = await _controller.UpdateAddToStock(int.MaxValue, 5);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    // SEARCH PRODUCTS

    [Fact]
    public async Task SearchProducts_WithMatchingName_ReturnsMatchingProducts()
    {
        await SeedProducts();

        var result = await _controller.SearchProducts("Ban");

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<ApiResGetProducts>(okResult.Value);

        Assert.Single(response.Products);
        Assert.Equal("Banana", response.Products[0].Name);
    }

    [Fact]
    public async Task SearchProducts_WithoutMatchingName_ReturnsEmptyCollection()
    {
        await SeedProducts();

        var result = await _controller.SearchProducts("Phone");

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<ApiResGetProducts>(okResult.Value);

        Assert.Empty(response.Products);
    }

    // CHECK STOCK LEVEL

    [Fact]
    public async Task CheckStockLevel_WithMinimumQuantity_ReturnsMatchingProducts()
    {
        await SeedProducts();

        var result = await _controller.CheckStockLevel(15, null);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<ApiResGetProducts>(okResult.Value);

        Assert.Single(response.Products);
        Assert.Equal("Laptop", response.Products[0].Name);
    }

    [Fact]
    public async Task CheckStockLevel_WithMaximumQuantity_ReturnsMatchingProducts()
    {
        await SeedProducts();

        var result = await _controller.CheckStockLevel(null, 15);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<ApiResGetProducts>(okResult.Value);

        Assert.Single(response.Products);
        Assert.Equal("Banana", response.Products[0].Name);
    }

    [Fact]
    public async Task CheckStockLevel_WithoutMatchingProducts_ReturnsEmptyCollection()
    {
        await SeedProducts();

        var result = await _controller.CheckStockLevel(30, null);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<ApiResGetProducts>(okResult.Value);

        Assert.Empty(response.Products);
    }
}
