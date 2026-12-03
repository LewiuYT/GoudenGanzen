using BuurtLab.Web.Data.Entities;
using Microsoft.EntityFrameworkCore;
namespace BuurtLab.Web.Data;

public class BuurtLabDBContext : DbContext {
    public BuurtLabDBContext(DbContextOptions<BuurtLabDBContext> options) : base(options) {
        //Database.SetInitializer<BuurtLabDBContext>(new CreateDatabaseIfNotExists<BuurtLabDBContext>());
    }
    public DbSet<MaterialEntity> MaterialEntities { get; set; }
    public DbSet<BorrowerEntity> BorrowerEntities { get; set; }
    public DbSet<BorrowingEntity> BorrowingEntities { get; set; }



    protected override void OnModelCreating(ModelBuilder modelBuilder) {
        base.OnModelCreating(modelBuilder);

        // Configure Material entity
        modelBuilder.Entity<MaterialEntity>(entity => {
            entity.ToTable("Materials");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name);
            entity.Property(e => e.Description);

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
            entity.Property(e => e.LastName);
            entity.Property(e => e.FirstName);
            entity.Property(e => e.PhoneNumber);
            entity.Property(e => e.Email);
            entity.Property(e => e.Street);
            entity.Property(e => e.City);
            entity.Property(e => e.PostalCode);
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
