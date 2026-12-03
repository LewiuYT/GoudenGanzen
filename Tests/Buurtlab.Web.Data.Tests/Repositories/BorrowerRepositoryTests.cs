using AwesomeAssertions;
using BuurtLab.Web.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace BuurtLab.Web.Data.Tests.Repositories
{
    public class BorrowerRepositoryTests
    {
        private readonly BuurtLabDBContext _ctx;
        private readonly BorrowerRepository _repository;

        public BorrowerRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<BuurtLabDBContext>() 
                .UseInMemoryDatabase($"tests-{Guid.NewGuid()}")
                .Options;
            _ctx = new BuurtLabDBContext(options);

            _repository = new BorrowerRepository(_ctx);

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
        public void BorrowerRepository_Update_UpdatesBorrower()
        {
            // Arrange
            var borrower = new Entities.BorrowerEntity
            {
                Id = 4,
                LastName = "Test",
                FirstName = "Name",
                PhoneNumber = "1234567890",
                Email = "Test.Name@fakemail.com",
                Street = "Test Street 1",
                City = "Test City",
                PostalCode = "1234AB"
            };

            _repository.Add(borrower);

            // Act

                borrower.LastName = "fake";
                borrower.FirstName = "reallyfake";
                borrower.PhoneNumber = "1234567888";
                borrower.Email = "fake.reallyfake@fakemail.com";
                borrower.Street = "fake Street 1";
                borrower.City = "fake City";
            borrower.PostalCode = "1233AB";
                   
            var result = _repository.Update(borrower);

            // Assert
            result.Should().NotBeNull();
            result!.Id.Should().Be(4);
            result.FirstName.Should().Be("reallyfake");
            result.LastName.Should().Be("fake");
            result.PhoneNumber.Should().Be("1234567888");
            result.Email.Should().Be("fake.reallyfake@fakemail.com");
            result.Street.Should().Be("fake Street 1");
            result.City.Should().Be("fake City");
            result.PostalCode.Should().Be("1233AB");  
            _repository.GetById(4).Should().NotBeNull();
        }
        

    [Fact]
        public void BorrowerRepository_Delete_DeletesBorrower()
        {
            // Arrange
            var borrower = new Entities.BorrowerEntity
            {
                Id = 5,
                LastName = "Test",
                FirstName = "Name",
                PhoneNumber = "1234567890",
                Email = "Test.Name@fakemail.com",
                Street = "Test Street 1",
                City = "Test City",
                PostalCode = "1234AB"
            };

            _ctx.BorrowerEntities.Add(borrower);
            _ctx.SaveChanges();

            // Act
            var result = _repository.Delete(5);

            // Assert
            result.Should().BeTrue();
            _repository.GetById(5).Should().BeNull();
           
        }
    }
}
