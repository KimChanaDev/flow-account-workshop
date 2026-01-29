using FlowAccountWorkshop.BusinessFlow.Product;
using FlowAccountWorkshop.Models.Request;
using Microsoft.AspNetCore.Mvc;
using FlowAccountWorkshop.BusinessLogic.Validation;
using FlowAccountWorkshop.Models.Response;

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
}