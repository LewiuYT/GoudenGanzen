using BuurtLab.Web.Data.Entities;
using Microsoft.EntityFrameworkCore;
namespace BuurtLab.Web.Data;

public class BuurtLabDbContext : DbContext
{
    public BuurtLabDbContext(DbContextOptions<BuurtLabDbContext> options) : base(options)
    {
    }

    public DbSet<MaterialEntity> Material => Set<MaterialEntity>();
    public DbSet<BorrowerEntity> Borrower => Set<BorrowerEntity>();
    public DbSet<BorrowingsEntity> Borrowing => Set<BorrowingsEntity>();
}