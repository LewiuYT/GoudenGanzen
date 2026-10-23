using BuurtLab.Web.Data.Repositories;
using BuurtLab.Web.Models.Models;
using BuurtLab.Web.Business.Mappers;

namespace BuurtLab.Web.Business.Services;

public class MaterialService {
    private readonly MaterialRepository _repository;
    private readonly MaterialMapper _mapper;

    public MaterialService(MaterialRepository repository, MaterialMapper mapper) {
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

    public IList<MaterialModel> GetAll() {
        var materials = _repository.GetAll();
        return materials.Select(_mapper.ToModel).ToList();
    }

    public IList<MaterialModel> GetMaterialSelectList() {
        return GetAll();
    }

    public MaterialModel Create(MaterialModel material) {
        var materialEntity = _mapper.ToEntity(material);
        var createdMaterial = _repository.Create(materialEntity);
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