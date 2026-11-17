using BuurtLab.Web.Data.Migrations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BuurtLab.Web.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace BuurtLab.Web.Data.Repositories;

public class MaterialRepository {
    private readonly BuurtLabDbContext _ctx;
    public MaterialRepository(DbContextOptions<BuurtLabDbContext> options) {
        _ctx = new BuurtLabDbContext(options);  
    }

    public IList<MaterialEntity> GetAll() {
        return _ctx.Material.ToList();
    }

    public MaterialEntity? GetById(int id) {
        return _ctx.Material.FirstOrDefault(m => m.Id == id);
    }

    public MaterialEntity Create(MaterialEntity material) {
        _ctx.Material.Add(material);
        _ctx.SaveChanges();
        return material;
    }

    public MaterialEntity Update(MaterialEntity material) {
        _ctx.Material.Update(material);
        _ctx.SaveChanges();
        return material;
    }

    public bool Delete(int id) {
        var material = _ctx.Material.SingleOrDefault(m => m.Id == id);
        if (material != null) {
            _ctx.Material.Remove(material);
            _ctx.SaveChanges();
            return true;
        }
        return false;
    }
}
