using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuurtLab.Web.Data.Tests.Repositories
{
    internal class MaterialRepositoryTests
    {

        public MaterialRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<BuurtLabDbContext>()
                .UseInMemoryDatabase($"tests-{Guid.NewGuid()}")
                .Options;



        }


    }
}
