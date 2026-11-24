using BuurtLab.Web.Models.Models;

namespace BuurtLab.Web.Business.Interfaces;

public interface IMaterialService {
    IReadOnlyList<MaterialModel> GetAll();
    MaterialModel? GetById(int id);
    MaterialModel Add(MaterialModel material);
    MaterialModel Update(MaterialModel material);
    bool Delete(int id);
}
