using Algorithms.BigO;

namespace Algorithms.Test.BigO;

public class LogarithmicTests
{
    [Theory]
    [InlineData(new int[] { 10, 20, 30, 40, 50, 60, 70 }, 60, new int[] { 5 })]
    [InlineData(new int[] { 10, 20, 30, 40, 50, 60, 70 }, 10, new int[] { 0 })]
    [InlineData(new int[] { 10, 20, 30, 40, 50, 60, 70 }, 70, new int[] { 6 })]
    [InlineData(new int[] { 10, 20, 30, 40, 50, 60, 70 }, 40, new int[] { 3 })]
    [InlineData(new int[] { 10, 20, 30 }, 25, new int[] { -1 })]
    [InlineData(new int[] { 10, 20, 30 }, 40, new int[] { -1 })]
    [InlineData(new int[] { 100 }, 100, new int[] { 0 })]
    [InlineData(new int[] { 100 }, 200, new int[] { -1 })]
    [InlineData(new int[] { }, 10, new int[] { -1 })]
    [InlineData(new int[] { 10, 20, 30, 40 }, 30, new int[] { 2 })]
    [InlineData(new int[] { 10, 20, 20, 40 }, 20, new int[] { 1, 2 })]
    [InlineData(new int[] { 10, 20, 30 }, 5, new int[] { -1 })]
    public void BinarySearchTest(int[] numbers, int target, int[] expected)
    {
        var logarithmic = new Logarithmic();


        var result = logarithmic.BinarySearch(numbers, target);
        Assert.Contains(result, expected);
    }
}
