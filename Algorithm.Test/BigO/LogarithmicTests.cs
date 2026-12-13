using Algorithms.BigO;

namespace Algorithms.Test.BigO;

public class LogarithmicTests
{
    [Theory]
    [InlineData(new int[] { 10, 20, 30, 40, 50, 60, 70 }, 60, 5)]
    [InlineData(new int[] { 10, 20, 30, 40, 50, 60, 70 }, 10, 0)]
    [InlineData(new int[] { 10, 20, 30, 40, 50, 60, 70 }, 70, 6)]
    [InlineData(new int[] { 10, 20, 30, 40, 50, 60, 70 }, 40, 3)]
    [InlineData(new int[] { 10, 20, 30 }, 25, -1)]
    [InlineData(new int[] { 10, 20, 30 }, 40, -1)]
    [InlineData(new int[] { 100 }, 100, 0)]
    [InlineData(new int[] { 100 }, 200, -1)]
    [InlineData(new int[] { }, 10, -1)]
    [InlineData(new int[] { 10, 20, 30, 40 }, 30, 2)]
    [InlineData(new int[] { 10, 20, 20, 40 }, 20, 1)]
    public void BinarySearchTest(int[] numbers, int target, int expected)
    {
        var logarithmic = new Logarithmic();


        var result = logarithmic.BinarySearch(numbers, target);
        Assert.Equal(expected, result);
    }
}
