using BuurtLab.Web.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace BuurtLab.Web.Data.Repositories;

public class BorrowingRepository : IBorrowingRepository
{
    private readonly BuurtLabDbContext _ctx;

    public BorrowingRepository(DbContextOptions<BuurtLabDbContext> options)
    {
        _ctx = new BuurtLabDbContext(options);
    }

    public IList<BorrowingEntity> GetAll()
    {
        return _ctx.Borrowing
            .Include(b => b.Borrower)
            .Include(b => b.Materials)
            .ToList();
    }

    public BorrowingEntity? GetById(int id)
    {
        return _ctx.Borrowing
            .Include(b => b.Borrower)
            .Include(b => b.Materials)
            .FirstOrDefault(b => b.Id == id);
    }

    public BorrowingEntity Create(BorrowingEntity borrowing)
    {
        _ctx.Borrowing.Add(borrowing);
        _ctx.SaveChanges();

        return borrowing;
    }

    public BorrowingEntity Update(BorrowingEntity borrowing)
    {
        _ctx.Borrowing.Update(borrowing);
        _ctx.SaveChanges();

        return borrowing;
    }

    public bool Delete(int id)
    {
        var borrowing = _ctx.Borrowing
            .FirstOrDefault(b => b.Id == id);

        if (borrowing == null)
        {
            return false;
        }

        _ctx.Borrowing.Remove(borrowing);
        _ctx.SaveChanges();

        return true;
    }
}