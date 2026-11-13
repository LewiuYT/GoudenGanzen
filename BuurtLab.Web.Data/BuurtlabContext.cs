using BuurtLab.Web.Data.Entities;
using Microsoft.EntityFrameworkCore;
namespace BuurtLab.Web.Data;

public class BuurtLabContext : DbContext, IBuurtLabContext {
    public BuurtLabContext() : base() {
        //Database.SetInitializer<BuurtLabContext>(new CreateDatabaseIfNotExists<BuurtLabContext>());
    }
    public DbSet<MaterialEntity> MaterialEntities { get; set; }
    public DbSet<BorrowerEntity> BorrowerEntities { get; set; }
    public DbSet<BorrowingsEntity> BorrowingEntities { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) {
        optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=BuurtLab;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30");
    }
}
