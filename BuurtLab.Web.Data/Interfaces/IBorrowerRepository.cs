using BuurtLab.Web.Data.Entities;

namespace BuurtLab.Web.Data.Interfaces;

public interface IBorrowerRepository {
    IReadOnlyList<BorrowerEntity> GetAll();
    BorrowerEntity? GetById(int id);
    BorrowerEntity Add(BorrowerEntity borrower);
    BorrowerEntity Update(BorrowerEntity borrower);
    bool Delete(int id);

}
