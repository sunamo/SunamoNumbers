namespace SunamoNumbers.Tests;

/// <summary>
/// Tests of GetLowest and LCF.
/// </summary>
public class LowestValueTests
{
    /// <summary>
    /// GetLowest skips excluded values, survives when all are excluded and leaves the input untouched.
    /// </summary>
    [Fact]
    public void GetLowestHandlesExcludedValues()
    {
        var candidates = new List<int> { 5, -1, 3 };
        Assert.Equal(3, NH.GetLowest(new List<int> { -1 }, candidates));
        Assert.Equal(new List<int> { 5, -1, 3 }, candidates);
        Assert.Equal(-1, NH.GetLowest(new List<int> { -1 }, new List<int> { -1, -1 }));
    }

    /// <summary>
    /// LCF terminates for coprime numbers and zero.
    /// </summary>
    [Theory]
    [InlineData(12, 18, 2)]
    [InlineData(9, 15, 3)]
    [InlineData(7, 9, 1)]
    [InlineData(0, 4, 0)]
    public void LcfReturnsLowestFactor(int first, int second, int expected)
    {
        Assert.Equal(expected, MH.LCF(first, second));
    }
}
