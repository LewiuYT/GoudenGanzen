using BuurtLab.Web.Data.Entities;
using BuurtLab.Web.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BuurtLab.Web.Data.Repositories;

public class BorrowerRepository : IBorrowerRepository
{   
    private readonly BuurtLabDbContext _ctx;
    
    public BorrowerRepository(DbContextOptions<BuurtLabDbContext> options)
    {
        _ctx = new BuurtLabDbContext(options);
    }

    public IReadOnlyList<BorrowerEntity> GetAll()
    {
        return _ctx.BorrowerEntities.ToList();
    }

    public BorrowerEntity? GetById(int id)
    {
        return _ctx.BorrowerEntities.FirstOrDefault(m => m.Id == id);
    }

    public BorrowerEntity Add(BorrowerEntity borrower)
    {
        _ctx.BorrowerEntities.Add(borrower);
        _ctx.SaveChanges();
        return borrower;
    }

    public BorrowerEntity Update(BorrowerEntity borrower)
    {
        _ctx.BorrowerEntities.Update(borrower);
        _ctx.SaveChanges();
        return borrower;
    }

    public bool Delete(int id)
    {
        var borrower = _ctx.BorrowerEntities.SingleOrDefault(m => m.Id == id);
        if (borrower != null)
        {
            _ctx.BorrowerEntities.Remove(borrower);
            _ctx.SaveChanges();
            return true;
        }
        return false;
    }
}


