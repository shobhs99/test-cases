using EnergyAssessment.Console.Infrastructure.FileFactory;
using FluentAssertions;
using Moq;
using Xunit;

namespace EnergyAssessment.Tests.Infrastructure;

public class FileReaderFactoryTests
{
    [Fact]
    public void Constructor_WithNullReaders_ThrowsArgumentNullException()
    {
        var act = () => new FileReaderFactory(null!);

        act.Should().Throw<ArgumentNullException>()
            .WithParameterName("readers");
    }

    [Fact]
    public void GetReader_WithSupportedExtension_ReturnsMatchingReader()
    {
        var jsonReader = CreateReader(".json");
        var factory = new FileReaderFactory([jsonReader.Object]);

        var reader = factory.GetReader("plans.json");

        reader.Should().BeSameAs(jsonReader.Object);
    }

    [Fact]
    public void GetReader_WithUppercaseExtension_ReturnsMatchingReader()
    {
        var jsonReader = CreateReader(".json");
        var factory = new FileReaderFactory([jsonReader.Object]);

        var reader = factory.GetReader("PLANS.JSON");

        reader.Should().BeSameAs(jsonReader.Object);
    }

    [Fact]
    public void GetReader_WithExtensionWithoutLeadingDot_StillMatches()
    {
        var jsonReader = CreateReader("json");
        var factory = new FileReaderFactory([jsonReader.Object]);

        var reader = factory.GetReader("plans.json");

        reader.Should().BeSameAs(jsonReader.Object);
    }

    [Fact]
    public void GetReader_WithUnsupportedExtension_ThrowsNotSupportedException()
    {
        var jsonReader = CreateReader(".json");
        var factory = new FileReaderFactory([jsonReader.Object]);

        var act = () => factory.GetReader("plans.pdf");

        act.Should().Throw<NotSupportedException>()
            .WithMessage("*'.pdf'*not supported*");
    }

    private static Mock<IFileReader> CreateReader(string extension)
    {
        var mock = new Mock<IFileReader>();
        mock.SetupGet(x => x.SupportedExtension).Returns(extension);
        return mock;
    }
}
