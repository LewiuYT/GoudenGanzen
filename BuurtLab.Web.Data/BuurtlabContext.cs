using BuurtLab.Web.Data.Entities;
using Microsoft.EntityFrameworkCore;
namespace BuurtLab.Web.Data;

public class BuurtLabContext : DbContext {
    public BuurtLabContext() : base() {
        //Database.SetInitializer<BuurtLabContext>(new CreateDatabaseIfNotExists<BuurtLabContext>());
    }
    public DbSet<MaterialEntity> MaterialEntities { get; set; }
    public DbSet<BorrowerEntity> BorrowerEntities { get; set; }
    public DbSet<BorrowingEntity> BorrowingEntities { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) {
        if (!optionsBuilder.IsConfigured) {
            optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=BuurtLab;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder) {
        base.OnModelCreating(modelBuilder);

        // Configure Material entity
        modelBuilder.Entity<MaterialEntity>(entity => {
            entity.ToTable("Materials");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).IsRequired().HasMaxLength(250);
            
            // Configure many-to-many relationship with Borrowing
            entity.HasMany(e => e.Borrowings)
                .WithMany(b => b.Materials)
                .UsingEntity("MaterialEntityBorrowingEntity",
                    j => j
                        .HasOne(typeof(BorrowingEntity))
                        .WithMany()
                        .HasForeignKey("MaterialsBId")
                        .OnDelete(DeleteBehavior.Cascade),
                    j => j
                        .HasOne(typeof(MaterialEntity))
                        .WithMany()
                        .HasForeignKey("MaterialsId")
                        .OnDelete(DeleteBehavior.Cascade));
        });

        // Configure Borrower entity
        modelBuilder.Entity<BorrowerEntity>(entity => {
            entity.ToTable("Borrowers");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(50);
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(50);
            entity.Property(e => e.PhoneNumber).IsRequired().HasMaxLength(20);
            entity.Property(e => e.Email).IsRequired();
            entity.Property(e => e.Street).IsRequired().HasMaxLength(100);
            entity.Property(e => e.City).IsRequired().HasMaxLength(50);
            entity.Property(e => e.PostalCode).IsRequired().HasMaxLength(10);
        });

        // Configure Borrowing entity
        modelBuilder.Entity<BorrowingEntity>(entity => {
            entity.ToTable("BorrowingEntities");
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Borrower)
                .WithMany(b => b.Borrowings)
                .HasForeignKey(e => e.BorrowerId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
