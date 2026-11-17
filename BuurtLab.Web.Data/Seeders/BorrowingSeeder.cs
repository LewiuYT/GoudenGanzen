using BuurtLab.Web.Data.Entities;
using Microsoft.EntityFrameworkCore;
namespace BuurtLab.Web.Data.Seeders;

public class BorrowingSeeder
{
    private readonly BuurtLabDbContext _ctx;
    public BorrowingSeeder(DbContextOptions<BuurtLabDbContext> options)
    {
        _ctx = new BuurtLabDbContext(options);
    }
    public void Seed()
    {
        if (_ctx.BorrowingEntities.Any())
        {
            return;
        }
        var borrowing1 = new BorrowingEntity()
        {
            BorrowerId = 1,
            LoanDurationDays = 7,
            DueDate = DateTime.Now.AddDays(7),
            BorrowedAt = DateTime.Now
        };
        var borrowing2 = new BorrowingEntity()
        {
            BorrowerId = 2,
            LoanDurationDays = 14,
            DueDate = DateTime.Now.AddDays(14),
            BorrowedAt = DateTime.Now
        };
        _ctx.BorrowingEntities.Add(borrowing1);
        _ctx.BorrowingEntities.Add(borrowing2);
        _ctx.SaveChanges();
    }
}