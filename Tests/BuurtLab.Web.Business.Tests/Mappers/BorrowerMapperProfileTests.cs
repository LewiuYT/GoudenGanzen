using AutoFixture;
using AutoMapper;
using AwesomeAssertions;
using BuurtLab.Web.Business.Mappers;
using BuurtLab.Web.Data.Entities;
using BuurtLab.Web.Models.Models;
using Microsoft.Extensions.Logging.Abstractions;

namespace BuurtLab.Web.Business.Tests.Mappers;
public class BorrowerMapperProfileTests
{
    private readonly Fixture _fixture;
    private readonly IMapper _mapper;

    public BorrowerMapperProfileTests()
    {
        _fixture = new AutoFixture.Fixture();
        _mapper = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<BorrowerMapperProfile>();
        }, NullLoggerFactory.Instance)
            .CreateMapper();
    }

    [Fact]
    public void BorrowerMapperProfile_ConfigurationIsValid()
    {
        // Arrange
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<BorrowerMapperProfile>();
        }, NullLoggerFactory.Instance);
        
        // Act & Assert
        config.AssertConfigurationIsValid();
    }

    [Fact]
    public void BorrowerMapperProfile_MapsBorrowerToBorrowerModel()
    {
        // Arrange
        var borrower = _fixture.Build<BorrowerEntity>()
            .With(x => x.Borrowings, new List<BorrowingEntity>())   
            .Create();
        
        // Act
        var result = _mapper.Map<BorrowerModel>(borrower);
        
        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(borrower.Id);
        result.FirstName.Should().Be(borrower.FirstName);
        result.Email.Should().Be(borrower.Email);
    }
}
