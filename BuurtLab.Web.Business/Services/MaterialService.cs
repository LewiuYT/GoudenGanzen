using BuurtLab.Web.Models.Models;
using BuurtLab.Web.Business.Mappers;
using BuurtLab.Web.Data.Repositories;

namespace BuurtLab.Web.Business.Services;

public class MaterialService : IMaterialSevice {
    private readonly IMaterialRepository _repository;
    private readonly MaterialMapper _mapper;

    public MaterialService(IMaterialRepository repository, MaterialMapper mapper) {
        _repository = repository;
        _mapper = mapper;
    }

    public MaterialModel? GetById(int id) {
        var material = _repository.GetById(id);
        if (material == null) {
            return null;
        }
        return _mapper.ToModel(material);
    }

    public IReadOnlyList<MaterialModel> GetAll() {
        var materials = _repository.GetAll();
        return materials.Select(_mapper.ToModel).ToList();
    }

    public IReadOnlyList<MaterialModel> GetMaterialSelectList() {
        return GetAll();
    }

    public MaterialModel Add(MaterialModel material) {
        var materialEntity = _mapper.ToEntity(material);
        var createdMaterial = _repository.Add(materialEntity);
        return _mapper.ToModel(createdMaterial);
    }

    public MaterialModel Update(MaterialModel material) {
        var materialEntity = _mapper.ToEntity(material);
        var updatedMaterial = _repository.Update(materialEntity);
        return _mapper.ToModel(updatedMaterial);
    }

    public bool Delete(int id) {
        return _repository.Delete(id);
    }
}