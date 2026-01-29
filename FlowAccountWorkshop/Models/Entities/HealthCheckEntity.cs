using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FlowAccountWorkshop.Models.Entities;

[Table("healthcheck", Schema = "postgres")]
public class HealthCheckEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public long Id { get; set; }
    [Column("description")]
    public string? Description { get; set; }
}
