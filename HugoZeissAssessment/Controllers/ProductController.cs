using HugoZeissAssessment.Data;
using HugoZeissAssessment.DbModels.Tables;
using HugoZeissAssessment.DTOs.ApiRequests;
using HugoZeissAssessment.DTOs.ApiResponses;
using HugoZeissAssessment.Services;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace HugoZeissAssessment.Controllers;

[ApiController]
[EnableCors("AllowAll")]
[Route("api/products")]
public class ProductController(AppDbContext context) : ControllerBase
{
    private readonly AppDbContext _context = context;
    private readonly ProductService _productService = new(context);

    [HttpGet]
    [Route("")]
    public async Task<ActionResult<ApiResGetProducts>> GetProducts()
    {
        ApiResGetProducts res = new ApiResGetProducts();
        List<Product> products = await _productService.SearchAsync();
        if(products.Count == 0)
            return NotFound();
        res.Products = products;
        return Ok(res);
    }
    
    [HttpPost]
    [Route("")]
    public async Task<ActionResult<ApiResGetProduct>> CreateProduct([FromBody] Product product)
    {
        ApiResGetProduct res = new ApiResGetProduct();
        Product newProduct = await _productService.CreateAsync(product);
        await _context.SaveChangesAsync();
        if (newProduct.Id == 0)
            return BadRequest();
        res.Product = newProduct;
        return Ok(res);
    }
    
    [HttpGet]
    [Route("{id}")]
    public async Task<ActionResult<ApiResGetProduct>> GetProduct(int id)
    {
        ApiResGetProduct res = new ApiResGetProduct();
        Product? product = await _productService.GetByIdAsync(id);
        if(product == null)
            return NotFound();
        res.Product = product;
        return Ok(res);
    }
    
    [HttpPut]
    [Route("{id}")]
    public async Task<ActionResult<ApiResGetProduct>> UpdateProduct(int id, [FromBody] Product product)
    {
        ApiResGetProduct res = new ApiResGetProduct(); 
        bool isUpdated = await _productService.UpdateAsync(id, product);
        if(!isUpdated)
            return NotFound();
        res.Product = product;
        return Ok(res);
    }
    
    [HttpDelete]
    [Route("{id}")]
    public async Task<ActionResult<ApiResGetProduct>> DeleteProduct(int id)
    {
        ApiResGetProduct res = new ApiResGetProduct(); 
        Product? product = await _productService.DeleteAsync(id);
        await _context.SaveChangesAsync();
        if(product == null)
            return NotFound();
        res.Product = product;
        return Ok(res);
    }
    
    //In assessment is a POST, should be PUT, we are updating quantity of a record
    [HttpPut]
    [Route("{id}/decrement-stock/{quantity}")]
    public async Task<ActionResult<ApiResGetProduct>> UpdateDecrementStock(int id, int quantity)
    {
        ApiResGetProduct res = new ApiResGetProduct(); 
        Product? product = await _productService.DecrementStockAsync(id, quantity);
        await _context.SaveChangesAsync();
        if(product == null)
            return NotFound();
        res.Product = product;
        return Ok(res);
    }
    
    //In assessment is a POST, should be PUT, we are updating quantity of a record
    [HttpPut]
    [Route("{id}/add-to-stock/{quantity}")]
    public async Task<ActionResult<ApiResGetProduct>> UpdateAddToStock(int id, int quantity)
    {
        ApiResGetProduct res = new ApiResGetProduct(); 
        Product? product = await _productService.AddToStockAsync(id, quantity);
        await _context.SaveChangesAsync();
        if(product == null)
            return NotFound();
        res.Product = product;
        return Ok(res);
    }
    
    [HttpGet]
    [Route("search")]
    public async Task<ActionResult<ApiResGetProducts>> SearchProducts(string? name)
    {
        ApiResGetProducts res = new ApiResGetProducts();
        List<Product> products = await _productService.SearchAsync(name);
        if(products.Count == 0)
            return NotFound();
        res.Products = products;
        return Ok(res);
    }
    
    [HttpGet]
    [Route("stock-level")]
    public async Task<ActionResult<ApiResGetProducts>> CheckStockLevel(int? min, int? max)
    {
        ApiResGetProducts res = new ApiResGetProducts();
        List<Product> products = await _productService.SearchAsync(null, min, max);
        if(products.Count == 0)
            return NotFound();
        res.Products = products;
        return Ok(res);
    }
}