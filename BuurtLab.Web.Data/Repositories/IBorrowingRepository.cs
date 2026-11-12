using BuurtLab.Web.Data.Entities;

namespace BuurtLab.Web.Data.Repositories;

public interface IBorrowingRepository
{
    BorrowingsEntity Create(BorrowingsEntity borrowing);
    bool Delete(int id);
    IList<BorrowingsEntity> GetAll();
    BorrowingsEntity? GetById(int id);
    BorrowingsEntity Update(BorrowingsEntity borrowing);
}