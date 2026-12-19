using Shouldly;
using Volo.Abp.Validation.StringValues;
using Xunit;

namespace Volo.Abp.Validation;

public class NumericValueValidator_Tests
{
    [Fact]
    public void IsValid_Should_Be_Inclusive_For_A_Valid_Range()
    {
        var validator = new NumericValueValidator(1, 10);

        validator.IsValid(1).ShouldBeTrue();
        validator.IsValid(10).ShouldBeTrue();
        validator.IsValid("5").ShouldBeTrue();
        validator.IsValid(0).ShouldBeFalse();
        validator.IsValid(11).ShouldBeFalse();
    }

    [Fact]
    public void IsValid_Should_Return_False_Without_Throwing_When_MinValue_Is_Greater_Than_MaxValue()
    {
        var validator = new NumericValueValidator(10, 1);

        validator.IsValid(5).ShouldBeFalse();
        validator.IsValid("5").ShouldBeFalse();
    }
}
