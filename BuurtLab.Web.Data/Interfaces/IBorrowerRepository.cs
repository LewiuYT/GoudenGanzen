using BuurtLab.Web.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuurtLab.Web.Data.Interfaces;

public interface IBorrowerRepository
{
    IReadOnlyList<BorrowerEntity> GetAll();
    BorrowerEntity? GetById(int id);
    BorrowerEntity Add(BorrowerEntity borrower);
    BorrowerEntity Update(BorrowerEntity borrower);
    bool Delete(int id);

}
