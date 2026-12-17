namespace Algorithms.Test.BigO;

public class LinearithmicTests
{
    [Theory]
    [InlineData(new int[] { 1, 3, 5 }, new int[] { 2, 4, 6 }, new int[] { 1, 2, 3, 4, 5, 6 })]
    [InlineData(new int[] { 1, 2, 3 }, new int[] { 4, 5, 6 }, new int[] { 1, 2, 3, 4, 5, 6 })]
    [InlineData(new int[] { 4, 5, 6 }, new int[] { 1, 2, 3 }, new int[] { 1, 2, 3, 4, 5, 6 })]
    [InlineData(new int[] { 1, 2, 3 }, new int[] { 2, 3, 4 }, new int[] { 1, 2, 2, 3, 3, 4 })]
    [InlineData(new int[] { 2, 2, 2 }, new int[] { 2, 2 }, new int[] { 2, 2, 2, 2, 2 })]
    [InlineData(new int[] { -5, -1, 3 }, new int[] { -3, 0, 2 }, new int[] { -5, -3, -1, 0, 2, 3 })]
    [InlineData(new int[] { 1 }, new int[] { 2, 3, 4, 5 }, new int[] { 1, 2, 3, 4, 5 })]
    [InlineData(new int[] { 1 }, new int[] { 1 }, new int[] { 1, 1 })]
    [InlineData(new int[] { }, new int[] { 1, 2, 3 }, new int[] { 1, 2, 3 })]
    [InlineData(new int[] { 1, 2, 3 }, new int[] { }, new int[] { 1, 2, 3 })]
    [InlineData(new int[] { }, new int[] { }, new int[] { })]
    public void MergeTest(int[] left, int[] right, int[] expected)
    {
        var linearithmic = new Algorithms.BigO.Linearithmic();
        int[] result = linearithmic.Merge(left, right);

        Assert.Equal(expected, result);
    }


    [Fact]
    public void MergeDoesNotModifyInputTest()
    {
        var linearithmic = new Algorithms.BigO.Linearithmic();

        int[] left = { 1, 3, 5 };
        int[] right = { 2, 4, 6 };

        linearithmic.Merge(left, right);

        Assert.Equal([1, 3, 5], left);
        Assert.Equal([2, 4, 6], right);
    }
}
