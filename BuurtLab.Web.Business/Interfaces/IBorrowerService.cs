using BuurtLab.Web.Models.Models;

namespace BuurtLab.Web.Business.Interfaces;

internal interface IBorrowerService
{
    IReadOnlyList<BorrowerModel> GetAll();
    BorrowerModel? GetById(int id);
    BorrowerModel Add(BorrowerModel borrower);
    BorrowerModel Update(BorrowerModel borrower);
    bool Delete(int id);

}
