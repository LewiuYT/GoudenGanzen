using AutoFixture;
using AwesomeAssertions;
using BuurtLab.Web.Business.Validators;
using BuurtLab.Web.Models.Models;
using FluentValidation.Results;
using FluentValidation.TestHelper;
using System;

namespace BuurtLab.Web.Business.Tests.Validators;

public class BorrowingValidatorTests
{
    private readonly Fixture _fixture;
    private readonly BorrowingValidator _validator;

    public BorrowingValidatorTests()
    {
        _fixture = new Fixture();
        _validator = new BorrowingValidator();
    }

    [Fact]
    public void Validate_ValidBorrowing_ReturnsValid()
    {
        // Arrange
        var model = _fixture.Build<BorrowingModel>()
            .With(x => x.Id, 1)
            .With(x => x.BorrowerId, 1)
            .With(x => x.BorrowedAt, DateTime.Now.AddDays(-1))
            .With(x => x.DueDate, DateTime.Now.AddDays(7))
            .Create();

        // Act
        ValidationResult  result = _validator.Validate(model);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_DueDateBeforeBorrowedAt_ReturnsErrorForDueDate()
    {
        // Arrange
        var model = _fixture.Build<BorrowingModel>()
            .With(x => x.Id, 1)
            .With(x => x.BorrowerId, 1)
            .With(x => x.BorrowedAt, DateTime.Now.AddDays(-1))
            .With(x => x.DueDate, DateTime.Now.AddDays(-2))
            .Create();

        // Act
        var result = _validator.TestValidate(model);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(error =>
            error.PropertyName == nameof(BorrowingModel.DueDate));
        result.ShouldNotHaveValidationErrorFor(x => x.BorrowedAt);
        result.ShouldHaveValidationErrorFor(x => x.DueDate)
            .WithErrorMessage("Due date must be after borrowed date.");
    }
}