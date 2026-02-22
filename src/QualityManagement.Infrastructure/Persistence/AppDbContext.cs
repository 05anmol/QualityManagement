using Microsoft.EntityFrameworkCore;
using QualityManagement.Domain.Entities;

namespace QualityManagement.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
}