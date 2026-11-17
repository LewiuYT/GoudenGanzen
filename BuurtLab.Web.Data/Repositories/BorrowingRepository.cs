using BuurtLab.Web.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace BuurtLab.Web.Data.Repositories;

public class BorrowingRepository : IBorrowingRepository
{
    private readonly BuurtLabContext _ctx;

    public BorrowingRepository()
    {
        _ctx = new BuurtLabContext();
    }

    public IList<BorrowingsEntity> GetAll()
    {
        return _ctx.BorrowingEntities
            .Include(b => b.Borrower)
            .Include(b => b.Materials)
            .ToList();
    }

    public BorrowingsEntity? GetById(int id)
    {
        return _ctx.BorrowingEntities
            .Include(b => b.Borrower)
            .Include(b => b.Materials)
            .FirstOrDefault(b => b.Id == id);
    }

    public BorrowingsEntity Create(BorrowingsEntity borrowing)
    {
        _ctx.BorrowingEntities.Add(borrowing);
        _ctx.SaveChanges();

        return borrowing;
    }

    public BorrowingsEntity Update(BorrowingsEntity borrowing)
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