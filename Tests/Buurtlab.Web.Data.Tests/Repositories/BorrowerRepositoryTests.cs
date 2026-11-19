using AwesomeAssertions;
using BuurtLab.Web.Data.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BuurtLab.Web.Data.Tests.Repositories
{
    public class BorrowerRepositoryTests
    {
        private readonly BuurtLabDbContext _ctx;
        private readonly BorrowerRepository _repository;

        public BorrowerRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<BuurtLabDbContext>()
                .UseInMemoryDatabase($"tests-{Guid.NewGuid()}")
                .Options;
            _ctx = new BuurtLabDbContext(options);

            _repository = new BorrowerRepository(options);

        }

        [Fact]
        public void BorrowerRepository_GetById_ReturnsNull()
        {
            // Arrange

            // Act
            var result = _repository.GetById(1);

            // Assert
            //Assert.NotNull(result);
            
            // Assert
            result.Should().BeNull();

        }

        [Fact]
        public void BorrowerRepository_GetById_ReturnsNotNull()
        {
            // Arrange
            _ctx.BorrowerEntities.Add(new Entities.BorrowerEntity
            {
                Id = 2,
                LastName = "Test",
                FirstName = "Name",
                PhoneNumber = "1234567890",
                Email = "Test.Name@fakemail.com",
                Street = "Test Street 1",
                City = "Test City",
                PostalCode = "1234AB"
            });
            _ctx.SaveChanges();

            // Act
            var result = _repository.GetById(2);
            
            // Assert
            result.Should().NotBeNull();
        }
        
        [Fact]
        public void BorrowerRepository_GetAll_ReturnsEmptyList()
        {
            // Arrange
            // Act
            var result = _repository.GetAll();

            // Assert
            result.Should().NotBeNull();
            result.Count.Should().Be(0);

        }

        [Fact]
        public void BorrowerRepository_Add_AddsBorrower()
        {
            // Arrange
            var borrower = new Entities.BorrowerEntity
            {
                Id = 3,
                LastName = "Test",
                FirstName = "Name",
                PhoneNumber = "1234567890",
                Email = "Test.Name@fakemail.com",
                Street = "Test Street 1",
                City = "Test City",
                PostalCode = "1234AB"
            };

            // Act
            _repository.Add(borrower);
            var result = _repository.GetAll();

            // Assert
            result.Should().NotBeNull();
            result.Count.Should().Be(1);

        }

        [Fact]
        public void BorrowerRepository_update_UpdateBorrower()
        {
            // Arrange
            // Act
            var result = _repository.GetAll();

            // Assert
            result.Should().NotBeNull();
            result.Count.Should().Be(0);

        }
    }
}
