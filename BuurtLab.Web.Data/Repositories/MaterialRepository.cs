using BuurtLab.Web.Data.Migrations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuurtLab.Web.Data.Repositories;

public class MaterialRepository {
    private BuurtLabContext ctx;
    public MaterialRepository() {
        ctx = new   BuurtLabContext();  
    }

}
