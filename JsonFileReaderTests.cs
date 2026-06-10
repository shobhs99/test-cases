using EnergyAssessment.Console.Infrastructure;
using EnergyAssessment.Console.Infrastructure.FileFactory;
using FluentAssertions;
using Moq;
using System.Text.Json;
using Xunit;

namespace EnergyAssessment.Tests.Infrastructure;

public class JsonFileReaderTests
{
    [Fact]
    public void Constructor_WithNullDataLoader_ThrowsArgumentNullException()
    {
        var validator = new Mock<IPlansValidator>();

        var act = () => new JsonFileReader(null!, validator.Object);

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Constructor_WithNullValidator_ThrowsArgumentNullException()
    {
        var loader = new Mock<IDataLoader>();

        var act = () => new JsonFileReader(loader.Object, null!);

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void SupportedExtension_ReturnsJson()
    {
        var loader = new Mock<IDataLoader>();
        var validator = new Mock<IPlansValidator>();
        var reader = new JsonFileReader(loader.Object, validator.Object);

        reader.SupportedExtension.Should().Be(".json");
    }

    [Fact]
    public void ReadFile_WithValidJson_DeserializesAndValidates()
    {
        var loader = new Mock<IDataLoader>();
        var validator = new Mock<IPlansValidator>();
        var reader = new JsonFileReader(loader.Object, validator.Object);

        loader.Setup(x => x.Load("plans.json")).Returns("""
[
  {
    "supplier_name": "EnergyOne",
    "plan_name": "PlanA",
    "standing_charge": 7,
    "prices": [
      { "rate": 10.5, "threshold": 100 },
      { "rate": 9.5 }
    ]
  }
]
""");

        var plans = reader.ReadFile("plans.json");

        plans.Should().HaveCount(1);
        plans[0].SupplierName.Should().Be("EnergyOne");
        plans[0].PlanName.Should().Be("PlanA");
        plans[0].StandingCharge.Should().Be(7);
        plans[0].Prices.Should().HaveCount(2);
        plans[0].Prices[0].Rate.Should().Be(10.5m);
        plans[0].Prices[0].Threshold.Should().Be(100);
        plans[0].Prices[1].Threshold.Should().BeNull();

        validator.Verify(x => x.Validate(It.IsAny<IReadOnlyList<PlanDto>>()), Times.Once);
    }

    [Fact]
    public void ReadFile_WithNullJson_ReturnsEmptyListAndValidates()
    {
        var loader = new Mock<IDataLoader>();
        var validator = new Mock<IPlansValidator>();
        var reader = new JsonFileReader(loader.Object, validator.Object);

        loader.Setup(x => x.Load("plans.json")).Returns("null");

        var plans = reader.ReadFile("plans.json");

        plans.Should().BeEmpty();
        validator.Verify(x => x.Validate(It.Is<IReadOnlyList<PlanDto>>(p => p.Count == 0)), Times.Once);
    }

    [Fact]
    public void ReadFile_WithInvalidJson_ThrowsJsonException()
    {
        var loader = new Mock<IDataLoader>();
        var validator = new Mock<IPlansValidator>();
        var reader = new JsonFileReader(loader.Object, validator.Object);

        loader.Setup(x => x.Load("plans.json")).Returns("{invalid-json}");

        var act = () => reader.ReadFile("plans.json");

        act.Should().Throw<JsonException>();
        validator.Verify(x => x.Validate(It.IsAny<IReadOnlyList<PlanDto>>()), Times.Never);
    }
}
