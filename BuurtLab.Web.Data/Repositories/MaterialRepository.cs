using BuurtLab.Web.Data.Migrations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BuurtLab.Web.Data.Entities;
using BuurtLab.Web.Data.Interfaces;

namespace BuurtLab.Web.Data.Repositories;

public class MaterialRepository : IMaterialRepository {
    private readonly BuurtLabContext _ctx;
    public MaterialRepository(BuurtLabContext ctx) {
        _ctx = ctx;  
    }

    public IReadOnlyList<MaterialEntity> GetAll() {
        return _ctx.MaterialEntities.ToList();
    }

    public MaterialEntity? GetById(int id) {
        return _ctx.MaterialEntities.FirstOrDefault(m => m.Id == id);
    }

    public MaterialEntity Add(MaterialEntity material) {
        _ctx.MaterialEntities.Add(material);
        _ctx.SaveChanges();
        return material;
    }

    public MaterialEntity Update(MaterialEntity material) {
        _ctx.MaterialEntities.Update(material);
        _ctx.SaveChanges();
        return material;
    }

    public bool Delete(int id) {
        var material = _ctx.MaterialEntities.SingleOrDefault(m => m.Id == id);
        if (material != null) {
            _ctx.MaterialEntities.Remove(material);
            _ctx.SaveChanges();
            return true;
        }
        return false;
    }
}
