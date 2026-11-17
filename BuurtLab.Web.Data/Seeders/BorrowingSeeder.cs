using BuurtLab.Web.Data.Entities;
namespace BuurtLab.Web.Data.Seeders;

public class BorrowingSeeder
{
    private readonly BuurtLabContext _ctx;
    public BorrowingSeeder()
    {
        _ctx = new BuurtLabContext();
    }
    public void Seed()
    {
        if (_ctx.BorrowingEntities.Any())
        {
            return;
        }
        var borrowing1 = new BorrowingsEntity()
        {
            BorrowerId = 1,
            LoanDurationDays = 7,
            DueDate = DateTime.Now.AddDays(7),
            BorrowedAt = DateTime.Now
        };
        var borrowing2 = new BorrowingsEntity()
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