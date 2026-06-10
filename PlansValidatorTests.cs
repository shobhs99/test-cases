using EnergyAssessment.Console.Infrastructure.FileFactory;
using FluentAssertions;
using Xunit;

namespace EnergyAssessment.Tests.Infrastructure;

public class PlansValidatorTests
{
    private readonly PlansValidator _validator = new();

    [Fact]
    public void Validate_WithValidPlans_DoesNotThrow()
    {
        var plans = new List<PlanDto>
        {
            new()
            {
                SupplierName = "energyOne",
                PlanName = "planA",
                StandingCharge = 7,
                Prices = [new PriceDto { Rate = 10m, Threshold = 100 }, new PriceDto { Rate = 8m }]
            }
        };

        var act = () => _validator.Validate(plans);

        act.Should().NotThrow();
    }

    [Fact]
    public void Validate_WithMissingRequiredFields_ThrowsPlanValidationExceptionWithErrors()
    {
        var plans = new List<PlanDto>
        {
            new()
            {
                SupplierName = "",
                PlanName = "   ",
                Prices = []
            }
        };

        var act = () => _validator.Validate(plans);

        var ex = act.Should().Throw<PlanValidationException>().Which;
        ex.Errors.Should().Contain(e => e.Contains("supplier_name") && e.Contains("required"));
        ex.Errors.Should().Contain(e => e.Contains("plan_name") && e.Contains("required"));
        ex.Errors.Should().Contain(e => e.Contains("prices") && e.Contains("at least one item"));
    }

    [Fact]
    public void Validate_WithNoStandardRate_ThrowsPlanValidationException()
    {
        var plans = new List<PlanDto>
        {
            new()
            {
                SupplierName = "energyOne",
                PlanName = "planA",
                Prices = [new PriceDto { Rate = 10m, Threshold = 100 }, new PriceDto { Rate = 8m, Threshold = 200 }]
            }
        };

        var act = () => _validator.Validate(plans);

        act.Should().Throw<PlanValidationException>()
            .Where(x => x.Errors.Any(e => e.Contains("standard rate") && e.Contains("required")));
    }

    [Fact]
    public void Validate_WithInvalidPriceAndStandingCharge_ThrowsPlanValidationException()
    {
        var plans = new List<PlanDto>
        {
            new()
            {
                SupplierName = "energyOne",
                PlanName = "planA",
                StandingCharge = -1,
                Prices = [new PriceDto { Rate = -10m }, new PriceDto { Rate = 8m, Threshold = 0 }]
            }
        };

        var act = () => _validator.Validate(plans);

        var ex = act.Should().Throw<PlanValidationException>().Which;
        ex.Errors.Should().Contain(e => e.Contains("rate") && e.Contains("greater than zero"));
        ex.Errors.Should().Contain(e => e.Contains("threshold") && e.Contains("greater than zero"));
        ex.Errors.Should().Contain(e => e.Contains("standing_charge") && e.Contains("cannot be negative"));
    }

    [Fact]
    public void Validate_WithDuplicateSupplierAndPlan_ThrowsPlanValidationException()
    {
        var plans = new List<PlanDto>
        {
            new()
            {
                SupplierName = " EnergyOne ",
                PlanName = " PlanA ",
                Prices = [new PriceDto { Rate = 10m }]
            },
            new()
            {
                SupplierName = "energyone",
                PlanName = "plana",
                Prices = [new PriceDto { Rate = 11m }]
            }
        };

        var act = () => _validator.Validate(plans);

        act.Should().Throw<PlanValidationException>()
            .Where(x => x.Errors.Any(e => e.Contains("Duplicate plan found")));
    }
}
