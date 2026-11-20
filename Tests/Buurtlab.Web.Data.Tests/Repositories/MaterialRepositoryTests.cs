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
            var result = _repository.GetById(0);

            // Assert
            Assert.Equal(null, result);

            // Assert
            result.Should().BeNull();
        }
    


        [Fact]
        public void MaterialRepository_GetAll_ReturnsEmptyList()
        {
            // Arrange
            // Act
            var result = _repository.GetAll();

            // Assert
            result.Should().NotBeNull();
            result.Count.Should().Be(1);

        }

        [Fact]
        public void MaterialRepository_Add_AddsMaterial()
        {
            // Arrange
            var material = new Entities.MaterialEntity
            {
                Id = 2,
                Description = "Another Description",
                Name = "Another Name"
            };

            // Act
            _repository.Add(material);
            var result = _repository.GetAll();

            // Assert
            result.Should().NotBeNull();
            result.Count.Should().Be(2);
        }

        [Fact]
        public void MaterialRepository_GetById_ReturnsNotNull()
        {
            // Arrange
            _ctx.MaterialEntities.Add(new Entities.MaterialEntity
            {
                Id = 2,
                Description = "Another Description",
                Name = "Another Name"
            });
            _ctx.SaveChanges();

            // Act
            var result = _repository.GetById(2);

            // Assert
            result.Should().NotBeNull();
        }

      

    }
}
