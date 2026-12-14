using Algorithms.BigO;

namespace Algorithms.Test.BigO;

public class LinearTests
{
    [Theory]
    [InlineData(new int[] { 30, 10, 80, 20, 50 }, 80)]
    [InlineData(new int[] { 10, 20, 30, 40, 50 }, 50)]
    [InlineData(new int[] { 50, 40, 30, 20, 10 }, 50)]
    [InlineData(new int[] { -10, -20, -30 }, -10)]
    [InlineData(new int[] { -10, 0, 10 }, 10)]
    [InlineData(new int[] { 100 }, 100)]
    [InlineData(new int[] { 50, 50, 50 }, 50)]
    [InlineData(new int[] { 0, 0, 0 }, 0)]
    [InlineData(new int[] { int.MinValue }, int.MinValue)]
    public void GetMaxTest(int[] numbers, int expected)
    {
        var linear = new Linear();
        var result = linear.GetMax(numbers);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void GetMaxTest_EmptyArray_ThrowsIndexOutOfRangeException()
    {
        var linear = new Linear();
        Assert.Throws<IndexOutOfRangeException>(() => linear.GetMax(Array.Empty<int>()));
    }

}
