using Algorithms.BigO;

namespace Algorithms.Test.BigO;

public class ConstantTests
{

    [Theory]
    [InlineData(new int[] { 10, 20, 30, 40, 50 }, 0, 10)]
    [InlineData(new int[] { 10, 20, 30, 40, 50 }, 3, 40)]
    [InlineData(new int[] { 10, 20, 30, 40, 50 }, 4, 50)]
    [InlineData(new int[] { 100}, 0, 100)]
    public void GetElementByIndex(int[] numbers, int index, int expected)
    {
        var constant = new Constant();


        var result = constant.GetElement(numbers, index);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(new int[] { 10, 20, 30 }, -1)]
    [InlineData(new int[] { 10, 20, 30 }, 3)]
    public void GetElementByIndex_OutOfRange(int[] numbers, int index)
    {
        var constant = new Constant();
        Assert.Throws<IndexOutOfRangeException>(() => constant.GetElement(numbers, index));
    }


}
