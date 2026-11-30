using BuurtLab.Web.Models.Models;

namespace BuurtLab.Web.Business.Interfaces;

public interface IBorrowingService {
    BorrowingModel Add(BorrowingModel borrowing);
    bool Delete(int id);
    IList<BorrowingModel> GetAll();
    BorrowingModel? GetById(int id);
    BorrowingModel Update(BorrowingModel borrowing);
}