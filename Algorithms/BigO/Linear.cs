namespace Algorithms.BigO;
/// <summary>
/// O(n) 線性時間複雜度 Linear Time Complexity
/// </summary>
public class Linear
{
    /// <summary>
    /// 找最大值
    /// </summary>
    public int GetMax(int[] numbers)
    {
        if (numbers == null || numbers.Length == 0)
        {
            throw new ArgumentException("Array is empty or null", nameof(numbers));
        }

        int max = numbers[0];
        for (int i = 1; i < numbers.Length; i++)
        {
            if (numbers[i] > max)
            {
                max = numbers[i];
            }
        }
        return max;
    }

}
