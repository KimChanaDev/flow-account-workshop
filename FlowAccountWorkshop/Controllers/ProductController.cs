using FlowAccountWorkshop.BusinessFlow.Product;
using FlowAccountWorkshop.BusinessLogic.Validation;
using FlowAccountWorkshop.Models.Request;
using FlowAccountWorkshop.Models.Response;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace FlowAccountWorkshop.Controllers;

[ApiController]
[Route("api")]
public class ProductController(ProductBusinessFlow productBusinessFlow) : ControllerBase
{
    [HttpPost("products", Name = "CreateProduct")]
    public IActionResult CreateProduct([FromBody] ProductRequest productRequest)
    {
        try
        {
            ProductResponse product = productBusinessFlow.CreateProduct(productRequest);
            return Created($"Created", product);
        }
        catch (CustomValidationException e)
        {
            return BadRequest(new { errors = e.Errors });
        }
        catch (Exception e)
        {
            return StatusCode(500,
                new { errors = new List<string> { "An unexpected error occurred." }, details = e.Message });
        }
    }

    [HttpGet("products", Name = "GetProduct")]
    public IActionResult GetProduct([FromQuery] string? category)
    {
        List<ProductResponse> products = productBusinessFlow.GetAllProducts(category);
        return Ok(products);
    }

    [HttpPost("products/sell", Name = "SellProduct")]
    public IActionResult SellProduct([FromBody] SellRequest req)
    {
        try
        {
            ProductResponse res = productBusinessFlow.SellProduct(req);
            return Ok(res);
        }
        catch (ValidationException e)
        {
            return BadRequest(new { errors = new List<string> { e.Message } });
        }
    }

    [HttpGet("products/search", Name = "SearchProducts")]
    public IActionResult SearchProducts([FromQuery] string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            return BadRequest(new { errors = new List<string> { "กรุณากรอก keyword" } });

        List<ProductResponse> products = productBusinessFlow.SearchProducts(keyword);
        return Ok(products);
    }

    [HttpPut("products/bulk-price-update", Name = "BulkPriceUpdate")]
    public IActionResult BulkPriceUpdate([FromBody] UpdatePriceRequest[] req)
    {
        UpdatePriceResponse res = productBusinessFlow.BulkPriceUpdate(req);
        return Ok(res);
    }
}