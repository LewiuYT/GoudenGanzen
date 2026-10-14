using Microsoft.EntityFrameworkCore;
namespace BuurtLab.Web.Data;

public class BuurtlabContext : DbContext {
    public BuurtlabContext () : base() { 
    
    }
    public DbSet<Entities.MaterialEntity> Materials { get; set; }
    public DbSet<Entities.BorrowerEntity> Borrowers { get; set; }
    public DbSet<Entities.BorrowingsEntity> Borrowings { get; set; }
}
