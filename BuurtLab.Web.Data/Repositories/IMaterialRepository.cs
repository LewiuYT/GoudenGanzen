using BuurtLab.Web.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuurtLab.Web.Data.Repositories;

public interface IMaterialRepository {
    IReadOnlyList<MaterialEntity> GetAll();
    MaterialEntity? GetById(int id);
    MaterialEntity Add(MaterialEntity material);
    MaterialEntity Update(MaterialEntity material);
    bool Delete(int id);
}
