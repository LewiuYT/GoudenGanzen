using AutoFixture;
using AutoFixture.Kernel;
using AutoMapper;
using AwesomeAssertions;
using BuurtLab.Web.Business.Mappers;
using BuurtLab.Web.Business.Services;
using BuurtLab.Web.Data.Entities;
using BuurtLab.Web.Data.Interfaces;
using BuurtLab.Web.Models.Models;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace BuurtLab.Web.Business.Tests.Services;

public class BorrowerServiceTests
{
    private readonly Fixture _fixture;
    private readonly Mock<IBorrowerRepository> _repository;
    private readonly Mock<IValidator<BorrowerModel>> _validator;
    private readonly IMapper _mapper;
    private readonly BorrowerService _service;

    public BorrowerServiceTests()
    {
        _fixture = new Fixture();
        _repository = new Mock<IBorrowerRepository>();
        _validator = new Mock<IValidator<BorrowerModel>>();
        _mapper = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<BorrowerMapperProfile>();
        }, NullLoggerFactory.Instance)
            .CreateMapper();

        // Setups
        _validator.Setup(v => v.Validate(It.IsAny<BorrowerModel>()))
            .Returns(new ValidationResult());

        _service = new BorrowerService(_validator.Object, _repository.Object, _mapper);
    }

    [Fact]
    public void GetBorrowerById_ExistingBorrower_ReturnsBorrower()
    {
        // Arrange
        var borrower = _fixture.Build<BorrowerEntity>()
            .With(x => x.Borrowings, new List<BorrowingEntity>())
            .Create();

        _repository.Setup(repository => repository.GetById(1))
            .Returns(borrower);

        // Act
        var result = _service.GetById(1);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeOfType<BorrowerModel>();
        result!.Id.Should().Be(borrower.Id);
        result.FirstName.Should().Be(borrower.FirstName);
        result.LastName.Should().Be(borrower.LastName);
        result.Email.Should().Be(borrower.Email);
    }

    [Fact]
    public void GetBorrowerById_NonExistingBorrower_ReturnsNull()
    {
        // Arrange
        _repository.Setup(repository => repository.GetById(It.IsAny<int>()))
            .Returns(null as BorrowerEntity);

        // Act
        var result = _service.GetById(1);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public void Add_InvalidBorrower_ThrowsValidationException_AndDoesNotCallRepository()
    {
        // Arrange
        var model = _fixture.Build<BorrowerModel>()
            .With(x => x.FirstName, string.Empty)
            .Create();

        _validator.Setup(validator => validator.Validate(It.IsAny<BorrowerModel>()))
            .Returns(new ValidationResult(new[]
            {
            new ValidationFailure(
                nameof(BorrowerModel.FirstName),
                "First name is required.")
            }));

        // Act
        var act = () => _service.Add(model);

        // Assert
        act.Should().Throw<ValidationException>();
        _repository.Verify(repository =>
            repository.Add(It.IsAny<BorrowerEntity>()), Times.Never());
    }
}