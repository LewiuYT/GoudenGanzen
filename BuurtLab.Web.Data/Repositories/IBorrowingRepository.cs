using BuurtLab.Web.Data.Entities;

namespace BuurtLab.Web.Data.Repositories;

public interface IBorrowingRepository
{
    BorrowingEntity Create(BorrowingEntity borrowing);
    bool Delete(int id);
    IList<BorrowingEntity> GetAll();
    BorrowingEntity? GetById(int id);
    BorrowingEntity Update(BorrowingEntity borrowing);
}