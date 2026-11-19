using AwesomeAssertions;
using BuurtLab.Web.Data.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BuurtLab.Web.Data.Tests.Repositories
{
    public class MaterialRepositoryTests
    {
        private readonly BuurtLabDbContext _ctx;
        private readonly MaterialRepository _repository;

        public MaterialRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<BuurtLabDbContext>()
                .UseInMemoryDatabase($"tests-{Guid.NewGuid()}")
                .Options;
            _ctx = new BuurtLabDbContext(options);

            _repository = new MaterialRepository(options);

            _ctx.MaterialEntities.Add(new Entities.MaterialEntity
            {
                Id = 1,
                Description = "Some Description",
                Name = "Dummy Name"
            });
            _ctx.SaveChanges();
        }

        [Fact]
        public void MaterialRepository_GetById_ReturnsNull()
        {
            // Arrange

            // Act
            var result = _repository.GetById(1);

            // Assert
            Assert.Equal(null, result);

            // Assert
            result.Should().BeNull();
        }
    }
}
