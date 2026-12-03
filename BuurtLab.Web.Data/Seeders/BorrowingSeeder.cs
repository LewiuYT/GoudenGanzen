using BuurtLab.Web.Data.Entities;
using Microsoft.EntityFrameworkCore;
namespace BuurtLab.Web.Data.Seeders;

public class BorrowingSeeder {
    private readonly BuurtLabDBContext _ctx;
    public BorrowingSeeder(BuurtLabDBContext ctx) {
        _ctx = ctx;
    }
    public void Seed() {
        if (_ctx.BorrowingEntities.Any()) {
            return;
        }

        var borrowerIds = _ctx.BorrowerEntities
            .OrderBy(b => b.Id)
            .Select(b => b.Id)
            .Take(2)
            .ToList();

        if (borrowerIds.Count < 2) {
            return;
        }

        var borrowing1 = new BorrowingEntity() {
            BorrowerId = borrowerIds[0],
            LoanDurationDays = 7,
            DueDate = DateTime.Now.AddDays(7),
            BorrowedAt = DateTime.Now
        };
        var borrowing2 = new BorrowingEntity() {
            BorrowerId = borrowerIds[1],
            LoanDurationDays = 14,
            DueDate = DateTime.Now.AddDays(14),
            BorrowedAt = DateTime.Now
        };
        _ctx.BorrowingEntities.Add(borrowing1);
        _ctx.BorrowingEntities.Add(borrowing2);
        _ctx.SaveChanges();
    }
}