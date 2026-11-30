using AutoMapper;
using BuurtLab.Web.Business.Interfaces;
using BuurtLab.Web.Data.Entities;
using BuurtLab.Web.Data.Interfaces;
using BuurtLab.Web.Models.Models;

namespace BuurtLab.Web.Business.Services;

public class MaterialService : IMaterialService {
    private readonly IMaterialRepository _repository;
    private readonly IMapper _mapper;

    public MaterialService(IMaterialRepository repository, IMapper mapper) {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    public MaterialModel? GetById(int id) {
        var material = _repository.GetById(id);
        if (material == null) {
            return null;
        }

        var model = _mapper.Map<MaterialModel>(material);

        return model;
    }

    public IReadOnlyList<MaterialModel> GetAll() {
        var materials = _repository.GetAll();
        return materials.Select(_mapper.Map<MaterialModel>).ToList();
    }

    public IReadOnlyList<MaterialModel> GetMaterialSelectList() {
        return GetAll();
    }

    public MaterialModel Add(MaterialModel material) {

        var entity = _mapper.Map<MaterialEntity>(material);

        var createdMaterial = _repository.Add(entity);
        return _mapper.Map<MaterialModel>(createdMaterial);
    }

    public MaterialModel Update(MaterialModel material) {
        var materialEntity = _mapper.Map<MaterialEntity>(material);
        var updatedMaterial = _repository.Update(materialEntity);
        return _mapper.Map<MaterialModel>(updatedMaterial);
    }

    public bool Delete(int id) {
        return _repository.Delete(id);
    }
}