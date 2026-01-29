using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FlowAccountWorkshop.Models.Entities;

[Table("products", Schema = "postgres")]
public class ProductEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [Column("name")]
    public string Name { get; set; } = null!;

    [Required]
    [Column("sku")]
    public string Sku { get; set; } = null!;

    [Required]
    [Column("price")]
    public decimal Price { get; set; }

    [Required]
    [Column("stock")]
    public int Stock { get; set; } = 0;

    [Required]
    [ForeignKey("Category")]
    [Column("category_id")]
    public int CategoryId { get; set; }

    public CategoryEntity Category { get; set; } = null!;

    [Required]
    [Column("is_deleted")]
    public bool IsDeleted { get; set; } = false;

    [Required]
    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public static ProductEntity Create(string name, string sku, decimal price, int stock, int categoryId)
    {
        return new ProductEntity
        {
            Name = name,
            Sku = sku,
            Price = price,
            Stock = stock,
            CategoryId = categoryId,
        };
    }
}