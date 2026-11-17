using BuurtLab.Web.Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuurtLab.Web.Business.Interfaces;

internal interface IBorrowerService
{
    IReadOnlyList<BorrowerModel> GetAll();
    BorrowerModel? GetById(int id);
    BorrowerModel Add(BorrowerModel borrower);
    BorrowerModel Update(BorrowerModel borrower);
    bool Delete(int id);

}
