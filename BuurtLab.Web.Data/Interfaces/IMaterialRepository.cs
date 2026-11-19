using BuurtLab.Web.Data.Entities;

namespace BuurtLab.Web.Data.Interfaces;

public interface IMaterialRepository {
    IReadOnlyList<MaterialEntity> GetAll();
    MaterialEntity? GetById(int id);
    MaterialEntity Add(MaterialEntity material);
    MaterialEntity Update(MaterialEntity material);
    bool Delete(int id);
}
