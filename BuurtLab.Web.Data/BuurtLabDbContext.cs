using BuurtLab.Web.Data.Entities;
using Microsoft.EntityFrameworkCore;
namespace BuurtLab.Web.Data;

public class BuurtLabDbContext : DbContext
{
    public BuurtLabDbContext(DbContextOptions<BuurtLabDbContext> options) : base(options)
    {
    }

    public DbSet<MaterialEntity> MaterialEntities => Set<MaterialEntity>();
    public DbSet<BorrowerEntity> BorrowerEntities => Set<BorrowerEntity>();
    public DbSet<BorrowingEntity> BorrowingEntities => Set<BorrowingEntity>();
}