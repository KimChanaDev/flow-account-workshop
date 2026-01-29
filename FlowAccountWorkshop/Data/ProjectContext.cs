using FlowAccountWorkshop.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace FlowAccountWorkshop.Data;

public abstract class ProjectContext<TContext>(DbContextOptions<TContext> options) : DbContext(options)
    where TContext : ProjectContext<TContext>
{
    public DbSet<HealthCheckEntity> HealthCheckEntity { get; set; }
    public DbSet<ProductEntity> ProductEntity { get; set; }
    public DbSet<CategoryEntity> CategoryEntity { get; set; }
}
