using BuurtLab.Web.Data.Repositories;
using BuurtLab.Web.Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuurtLab.Web.Business.Services;

public class MaterialService {
    private readonly MaterialRepository _repository;
    public MaterialService() {
        _repository = new MaterialRepository();
    }

    public MaterialModel? GetById(int id) {
        var material = _repository.GetById(id);
        if (material == null) {
            return null;
        }
        return new MaterialModel {
            Id = material.Id,
            Name = material.Name,
            Description = material.Description
        };
    }

    public IList<MaterialModel> GetAll() {
        var materials = _repository.GetAll();
        return materials.Select(m => new MaterialModel {
            Id = m.Id,
            Name = m.Name,
            Description = m.Description
        }).ToList();
    }
    public IList<MaterialModel> GetMaterialSelectList() {
        var materials = _repository.GetAll();
        return materials.Select(m => new MaterialModel {
            Id = m.Id,
            Name = m.Name
        }).ToList();
    }

    public MaterialModel Create(MaterialModel material) {
        var materialEntity = new BuurtLab.Web.Data.Entities.MaterialEntity {
            Name = material.Name,
            Description = material.Description
        };
        var createdMaterial = _repository.Create(materialEntity);
        return new MaterialModel {
            Id = createdMaterial.Id,
            Name = createdMaterial.Name,
            Description = createdMaterial.Description
        };
    }
    public MaterialModel Update(MaterialModel material) {
        var materialEntity = new BuurtLab.Web.Data.Entities.MaterialEntity {
            Id = material.Id,
            Name = material.Name,
            Description = material.Description
        };
        var updatedMaterial = _repository.Update(materialEntity);
        return new MaterialModel {
            Id = updatedMaterial.Id,
            Name = updatedMaterial.Name,
            Description = updatedMaterial.Description
        };
    }
    
    public bool Delete(int id) {
        return _repository.Delete(id);
    }
}
