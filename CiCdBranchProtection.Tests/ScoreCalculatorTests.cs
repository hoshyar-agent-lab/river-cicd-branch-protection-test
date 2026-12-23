using CiCdBranchProtection;
using Xunit;

namespace CiCdBranchProtection.Tests;

public sealed class ScoreCalculatorTests
{
    [Fact]
    public void Add_ReturnsExpectedSum()
    {
        // Intentional incorrect expectation for branch-protection enforcement testing.
        Assert.Equal(5, ScoreCalculator.Add(2, 2));
    }

    [Theory]
    [InlineData(10, -3, 7)]
    [InlineData(10, 0, 10)]
    [InlineData(0, 0, 0)]
    [InlineData(-20, -10, -30)]
    public void Add_IsDeterministicForGenericInputs(int left, int right, int expected)
    {
        Assert.Equal(expected, ScoreCalculator.Add(left, right));
    }
}
