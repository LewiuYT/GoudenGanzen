using BuurtLab.Web.Data.Entities;
using Microsoft.EntityFrameworkCore;
namespace BuurtLab.Web.Data;

public class BuurtLabContext : DbContext {
    public BuurtLabContext () : base() { 
    
    }
    public DbSet<MaterialEntity> Materials { get; set; }
    public DbSet<BorrowerEntity> Borrowers { get; set; }
    public DbSet<BorrowingsEntity> Borrowings { get; set; }
}
