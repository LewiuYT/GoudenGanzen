using BuurtLab.Web.Data.Entities;
using BuurtLab.Web.Models.Models;

namespace BuurtLab.Web.Business.Mappers;

public sealed class MaterialMapper {
    public MaterialModel ToModel(MaterialEntity entity) {
        if (entity == null) return null;
        return new MaterialModel {
            Id = entity.Id,
            Name = entity.Name,
            Description = entity.Description
        };
    }
    public MaterialEntity ToEntity(MaterialModel model) {
        if (model == null) return null;
        return new MaterialEntity {
            Id = model.Id,
            Name = model.Name,
            Description = model.Description
        };
    }
    public void UpdateEntity(MaterialEntity entity, MaterialModel model) {
        if (entity == null || model == null) return;
        entity.Name = model.Name;
        entity.Description = model.Description;
    }
}
