using BuurtLab.Web.Data.Entities;
using BuurtLab.Web.Data.Interfaces;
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
        return _ctx.BorrowingEntities
            .Include(b => b.Borrower)
            .Include(b => b.Materials)
            .ToList();
    }

    public BorrowingEntity? GetById(int id)
    {
        return _ctx.BorrowingEntities
            .Include(b => b.Borrower)
            .Include(b => b.Materials)
            .FirstOrDefault(b => b.Id == id);
    }

    public BorrowingEntity Create(BorrowingEntity borrowing)
    {
        _ctx.BorrowingEntities.Add(borrowing);
        _ctx.SaveChanges();

        return borrowing;
    }

    public BorrowingEntity Update(BorrowingEntity borrowing)
    {
        _ctx.BorrowingEntities.Update(borrowing);
        _ctx.SaveChanges();

        return borrowing;
    }

    public bool Delete(int id)
    {
        var borrowing = _ctx.BorrowingEntities
            .FirstOrDefault(b => b.Id == id);

        if (borrowing == null)
        {
            return false;
        }

        _ctx.BorrowingEntities.Remove(borrowing);
        _ctx.SaveChanges();

        return true;
    }
}