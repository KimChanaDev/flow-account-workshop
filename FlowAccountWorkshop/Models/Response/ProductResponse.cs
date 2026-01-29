using FlowAccountWorkshop.Models.Entities;

namespace FlowAccountWorkshop.Models.Response;

public class ProductResponse
{
    public string? name { get; set; }
    public string? sku { get; set; }
    public decimal price { get; set; }
    public int stock { get; set; }
    public string? category { get; set; }
    public DateTime createdAt { get; set; }

    public static ProductResponse CreateFromProductEntity(ProductEntity productEntity)
    {
        return new ProductResponse()
        {
            name = productEntity.Name,
            sku = productEntity.Sku,
            price = productEntity.Price,
            stock = productEntity.Stock,
            category = productEntity.Category.Name,
            createdAt = productEntity.CreatedAt
        };
    }
}