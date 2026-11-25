using AwesomeAssertions;
using BuurtLab.Web.Data.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BuurtLab.Web.Data.Tests.Repositories
{
    public class BorrowingRepositoryTests
    {
        private readonly BuurtLabDbContext _ctx;
        private readonly BorrowingRepository _repository;

        public BorrowingRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<BuurtLabDbContext>()
                .UseInMemoryDatabase($"tests-{Guid.NewGuid()}")
                .Options;
            _ctx = new BuurtLabDbContext(options);

            _repository = new BorrowingRepository(options);

        }

        [Fact]
        public void BorrowingRepository_GetById_ReturnsNull()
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
        public void BorrowingRepository_GetById_ReturnsNotNull()
        {
            // Arrange
            _ctx.BorrowingEntities.Add(new Entities.BorrowingEntity
            {
                Id = 2,
                BorrowerId = 1,
                BorrowedAt = DateTime.Now,
                DueDate = DateTime.Now.AddDays(7),
                ReturnedAt = null,
                LoanDurationDays = 7
            });
            _ctx.SaveChanges();

            // Act
            var result = _repository.GetById(2);

            // Assert
            result.Should().NotBeNull();
        }

        [Fact]
        public void BorrowingRepository_GetAll_ReturnsEmptyList()
        {
            // Arrange
            // Act
            var result = _repository.GetAll();

            // Assert
            result.Should().NotBeNull();
            result.Count.Should().Be(0);

        }

        [Fact]
        public void BorrowingRepository_Add_AddsBorrowing()
        {
            // Arrange
            var borrowing = new Entities.BorrowingEntity
            {
                Id = 3,
                BorrowerId = 1,
                BorrowedAt = DateTime.Now,
                DueDate = DateTime.Now.AddDays(7),
                ReturnedAt = null,
                LoanDurationDays = 7
            };

            // Act
            _repository.Add(borrowing); }

        [Fact]

        public void BorrowingRepository_Update_UpdatesBorrowing()
        {
            // Arrange
            var borrowing = new Entities.BorrowingEntity
            {
                Id = 4,
                BorrowerId = 1,
                BorrowedAt = DateTime.Now,
                DueDate = DateTime.Now.AddDays(7),
                ReturnedAt = null,
                LoanDurationDays = 7
            };
            _repository.Add(borrowing);
            // Act
            borrowing.BorrowerId = 2;
            borrowing.BorrowedAt = DateTime.Now.Date.AddDays(1);
            borrowing.DueDate = DateTime.Now.Date.AddDays(8);
            borrowing.ReturnedAt = DateTime.Now.Date.AddDays(10);
            borrowing.LoanDurationDays = 10;
            var result = _repository.Update(borrowing);
            // Assert
            result.Should().NotBeNull();
            result!.Id.Should().Be(4);
            result.BorrowerId.Should().Be(2);
            result.BorrowedAt.Should().Be(DateTime.Now.Date.AddDays(1));
            result.DueDate.Should().Be(DateTime.Now.Date.AddDays(8));
            result.ReturnedAt.Should().Be(DateTime.Now.Date.AddDays(10));
            result.LoanDurationDays.Should().Be(10);
            _repository.GetById(4).Should().NotBeNull();
        }





        [Fact]
       public void BorrowingRepository_Delete_DeletesBorrowing()
        {
        // Arrange
        var borrowing = new Entities.BorrowingEntity
        {
            Id = 5,
            BorrowerId = 1,
            BorrowedAt = DateTime.Now,
            DueDate = DateTime.Now.AddDays(7),
            ReturnedAt = null,
            LoanDurationDays = 7
        };

        _ctx.BorrowingEntities.Add(borrowing);
        _ctx.SaveChanges();

        // Act
        var result = _repository.Delete(5);

        // Assert
        result.Should().BeTrue();
        _repository.GetById(5).Should().BeNull();

        }
    }
}
