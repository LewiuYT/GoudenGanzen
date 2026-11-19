using BuurtLab.Web.Data.Entities;

namespace BuurtLab.Web.Data.Interfaces;

public interface IBorrowingRepository
{
    BorrowingEntity Add(BorrowingEntity borrowing);
    bool Delete(int id);
    IList<BorrowingEntity> GetAll();
    BorrowingEntity? GetById(int id);
    BorrowingEntity Update(BorrowingEntity borrowing);
}