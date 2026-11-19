using BuurtLab.Web.Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuurtLab.Web.Business.Interfaces;

public interface IMaterialService {
    IReadOnlyList<MaterialModel> GetAll();
    MaterialModel? GetById(int id);
    MaterialModel Add(MaterialModel material);
    MaterialModel Update(MaterialModel material);
    bool Delete(int id);
}
